using FarmaDesk.DataAccess;
using FarmaDesk.Entity;
using Microsoft.EntityFrameworkCore;

namespace FarmaDesk.BusinessLogic;

public sealed class CompraRepository
{
    private readonly AppDBContext context;
    public CompraRepository(AppDBContext context) => this.context = context;

    public List<Supplier> GetSuppliers() => context.Proveedores.AsNoTracking()
        .Where(s => s.ID_Estado == EstadoIds.Activo).OrderBy(s => s.Proveedor).ToList();

    public List<ProductoEntity> GetProducts() => context.Productos.AsNoTracking()
        .Where(p => p.ID_Estado == EstadoIds.Activo).OrderBy(p => p.Producto).ToList();

    public List<PresentacionesEntity> GetPresentations(int productId) => context.Presentaciones.AsNoTracking()
        .Where(p => p.ID_Producto == productId && p.ID_Estado == EstadoIds.Activo).OrderBy(p => p.Presentacion).ToList();

    public List<CompraResumen> GetAll() => context.Compras.AsNoTracking()
        .Join(context.Proveedores.AsNoTracking(), c => c.ID_Proveedor, s => s.ID_Proveedor,
            (c, s) => new { Compra = c, Proveedor = s.Proveedor })
        .OrderByDescending(x => x.Compra.Fecha)
        .AsEnumerable()
        .Select(x => new CompraResumen(x.Compra.ID_Compra, x.Proveedor, x.Compra.Fecha, x.Compra.Total, x.Compra.Observaciones))
        .ToList();

    public int Save(int supplierId, int userId, DateTime date, string? notes, IReadOnlyCollection<DetalleCompra> lines)
    {
        if (supplierId <= 0) throw new ArgumentException("Seleccione un proveedor.");
        if (userId <= 0) throw new ArgumentException("No se encontró el usuario actual.");
        if (lines.Count == 0) throw new ArgumentException("Agregue al menos un detalle de compra.");
        if (!context.Proveedores.Any(s => s.ID_Proveedor == supplierId && s.ID_Estado == EstadoIds.Activo)) throw new InvalidOperationException("El proveedor no existe o está inactivo.");

        using var transaction = context.Database.BeginTransaction();
        var purchase = new ComprasEntity { ID_Proveedor = supplierId, ID_Usuario = userId, Fecha = date, Observaciones = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(), Total = lines.Sum(l => l.Subtotal) };
        context.Compras.Add(purchase);
        context.SaveChanges();

        foreach (var line in lines)
        {
            if (line.Quantity <= 0 || line.UnitsPerPresentation <= 0 || line.Price < 0) throw new ArgumentException("Los valores del detalle de compra no son válidos.");
            context.DetallesCompras.Add(new Detalle_ComprasEntity
            {
                ID_Compra = purchase.ID_Compra, ID_Producto = line.ProductId, ID_Presentacion = line.PresentationId,
                Cantidad_Por_Presentacion = line.UnitsPerPresentation, Cantidad = line.Quantity,
                Precio_Compra = line.Price, Subtotal = line.Subtotal
            });

            var inventory = context.Inventario.FirstOrDefault(i => i.ID_Producto == line.ProductId);
            if (inventory is null)
                context.Inventario.Add(new InventarioEntity { ID_Producto = line.ProductId, Stock_Unidades = line.TotalUnits, Fecha_Actualizacion = date });
            else { inventory.Stock_Unidades += line.TotalUnits; inventory.Fecha_Actualizacion = date; }
            context.MovimientosInventario.Add(new Movimientos_InventarioEntity
            {
                ID_Producto = line.ProductId, Tipo = "COMPRA", Cantidad_Unidades = line.TotalUnits,
                ID_Compra = purchase.ID_Compra, ID_Usuario = userId, Fecha = date, Observacion = "Entrada por compra"
            });
        }
        context.SaveChanges();
        transaction.Commit();
        return purchase.ID_Compra;
    }
}

public sealed record DetalleCompra(int ProductId, int PresentationId, string ProductName, string PresentationName, int UnitsPerPresentation, int Quantity, decimal Price)
{
    public int TotalUnits => UnitsPerPresentation * Quantity;
    public decimal Subtotal => Quantity * Price;
}

public sealed record CompraResumen(int ID_Compra, string Proveedor, DateTime Fecha, decimal Total, string? Observaciones);
