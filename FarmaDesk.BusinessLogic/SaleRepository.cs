using FarmaDesk.DataAccess;
using FarmaDesk.Entity;
using Microsoft.EntityFrameworkCore;

namespace FarmaDesk.BusinessLogic;

public sealed record SaleLineRequest(int PresentationId, int Quantity);
public sealed record SaleProductOption(int PresentationId, string Description, decimal UnitPrice, int EquivalentUnits);
public sealed record SaleHistoryRow(int SaleId, DateTime Date, string Customer, string User, decimal Discount, decimal Total);
public sealed record SaleDetailRow(string Product, string Presentation, int Quantity, int TotalUnits, decimal UnitPrice, decimal Subtotal);

public class SaleRepository
{
    private readonly AppDBContext context;

    public SaleRepository(AppDBContext context) => this.context = context;

    public List<Customer> GetCustomers() => context.Clientes
        .Where(customer => customer.ID_Estado == EstadoIds.Activo)
        .AsNoTracking()
        .OrderBy(customer => customer.Nombre)
        .ThenBy(customer => customer.Apellido)
        .ToList();

    public List<SaleProductOption> GetProductOptions() => context.Presentaciones
        .Include(presentation => presentation.Producto)
        .Where(presentation => presentation.ID_Estado == EstadoIds.Activo && presentation.Producto.ID_Estado == EstadoIds.Activo)
        .AsNoTracking()
        .OrderBy(presentation => presentation.Producto.Producto)
        .ThenBy(presentation => presentation.Presentacion)
        .Select(presentation => new SaleProductOption(
            presentation.ID_Presentacion,
            presentation.Producto.Producto + " - " + presentation.Presentacion,
            presentation.Precio_Venta,
            presentation.Unidades_Equivalentes))
        .ToList();

    public List<SaleHistoryRow> GetSalesHistory() => (
        from sale in context.Ventas.AsNoTracking()
        join user in context.Usuarios.AsNoTracking() on sale.ID_Usuario equals user.ID_Usuario
        join customer in context.Clientes.AsNoTracking() on sale.ID_Cliente equals (int?)customer.ID_Cliente into customerGroup
        from customer in customerGroup.DefaultIfEmpty()
        orderby sale.Fecha descending
        select new SaleHistoryRow(
            sale.ID_Venta,
            sale.Fecha,
            customer == null ? "Consumidor final" : customer.Nombre + " " + customer.Apellido,
            user.Nombre,
            sale.Descuento,
            sale.Total))
        .ToList();

    public List<SaleDetailRow> GetSaleDetails(int saleId) => (
        from detail in context.DetallesVentas.AsNoTracking()
        join presentation in context.Presentaciones.AsNoTracking() on detail.ID_Presentacion equals presentation.ID_Presentacion
        join product in context.Productos.AsNoTracking() on detail.ID_Producto equals product.ID_Producto
        where detail.ID_Venta == saleId
        orderby product.Producto, presentation.Presentacion
        select new SaleDetailRow(
            product.Producto,
            presentation.Presentacion,
            detail.Cantidad,
            detail.Unidades_Totales,
            detail.Precio_Unitario,
            detail.Subtotal))
        .ToList();

    public bool HasOpenCashRegister(int userId) => context.Cajas.Any(cash =>
        cash.ID_Usuario == userId && cash.Fecha_Cierre == null && cash.ID_Estado == EstadoIds.Abierta);

    public decimal RegisterSale(int userId, int? customerId, decimal discount, IReadOnlyCollection<SaleLineRequest> requestedLines)
    {
        if (requestedLines.Count == 0)
            throw new InvalidOperationException("Agregue al menos un producto a la venta.");
        if (discount < 0)
            throw new ArgumentOutOfRangeException(nameof(discount), "El descuento no puede ser negativo.");

        var cashRegister = context.Cajas.FirstOrDefault(cash =>
            cash.ID_Usuario == userId && cash.Fecha_Cierre == null && cash.ID_Estado == EstadoIds.Abierta);
        if (cashRegister is null)
            throw new InvalidOperationException("Debe abrir una caja antes de registrar una venta.");

        using var transaction = context.Database.BeginTransaction();

        var presentationIds = requestedLines.Select(line => line.PresentationId).Distinct().ToList();
        var presentations = context.Presentaciones
            .Include(presentation => presentation.Producto)
            .Where(presentation => presentationIds.Contains(presentation.ID_Presentacion))
            .ToDictionary(presentation => presentation.ID_Presentacion);

        var lines = new List<(PresentacionesEntity Presentation, int Quantity, int TotalUnits, decimal Subtotal)>();
        var requestedUnitsByProduct = new Dictionary<int, int>();
        foreach (var requestedLine in requestedLines)
        {
            if (requestedLine.Quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(requestedLine.Quantity), "La cantidad debe ser mayor que cero.");
            if (!presentations.TryGetValue(requestedLine.PresentationId, out var presentation) ||
                presentation.ID_Estado != EstadoIds.Activo || presentation.Producto.ID_Estado != EstadoIds.Activo)
                throw new InvalidOperationException("La presentación seleccionada ya no está disponible.");

            var totalUnits = requestedLine.Quantity * presentation.Unidades_Equivalentes;
            requestedUnitsByProduct[presentation.ID_Producto] = requestedUnitsByProduct.GetValueOrDefault(presentation.ID_Producto) + totalUnits;
            lines.Add((presentation, requestedLine.Quantity, totalUnits, requestedLine.Quantity * presentation.Precio_Venta));
        }

        foreach (var requestedProduct in requestedUnitsByProduct)
        {
            var inventory = context.Inventario.FirstOrDefault(item => item.ID_Producto == requestedProduct.Key);
            if (inventory is null || inventory.Stock_Unidades < requestedProduct.Value)
            {
                var productName = presentations.Values.First(presentation => presentation.ID_Producto == requestedProduct.Key).Producto.Producto;
                throw new InvalidOperationException($"Stock insuficiente para {productName}.");
            }
        }

        var total = lines.Sum(line => line.Subtotal) - discount;
        if (total < 0)
            throw new InvalidOperationException("El descuento no puede ser mayor que el subtotal.");

        var sale = new VentasEntity
        {
            ID_Cliente = customerId,
            ID_Usuario = userId,
            ID_Caja = cashRegister.ID_Caja,
            Fecha = DateTime.Now,
            Total = total,
            Descuento = discount
        };
        context.Ventas.Add(sale);
        context.SaveChanges();

        foreach (var line in lines)
        {
            var inventory = context.Inventario.First(item => item.ID_Producto == line.Presentation.ID_Producto);
            inventory.Stock_Unidades -= line.TotalUnits;
            inventory.Fecha_Actualizacion = DateTime.Now;

            context.DetallesVentas.Add(new Detalle_VentasEntity
            {
                ID_Venta = sale.ID_Venta,
                ID_Producto = line.Presentation.ID_Producto,
                ID_Presentacion = line.Presentation.ID_Presentacion,
                Cantidad = line.Quantity,
                Unidades_Totales = line.TotalUnits,
                Precio_Unitario = line.Presentation.Precio_Venta,
                Subtotal = line.Subtotal
            });
            context.MovimientosInventario.Add(new Movimientos_InventarioEntity
            {
                ID_Producto = line.Presentation.ID_Producto,
                Tipo = "SALIDA",
                Cantidad_Unidades = line.TotalUnits,
                ID_Venta = sale.ID_Venta,
                ID_Usuario = userId,
                Fecha = DateTime.Now,
                Observacion = "Salida por venta"
            });
        }

        context.SaveChanges();
        transaction.Commit();
        return total;
    }
}
