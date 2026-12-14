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

    public CompraCabecera? GetHeader(int purchaseId) => context.Compras.AsNoTracking()
        .Where(c => c.ID_Compra == purchaseId)
        .Join(context.Proveedores.AsNoTracking(), c => c.ID_Proveedor, s => s.ID_Proveedor,
            (c, s) => new { c.ID_Compra, c.ID_Proveedor, Proveedor = s.Proveedor, c.Fecha, c.Observaciones })
        .AsEnumerable()
        .Select(x => new CompraCabecera(x.ID_Compra, x.ID_Proveedor, x.Proveedor, x.Fecha, x.Observaciones))
        .FirstOrDefault();
    public List<DetalleCompraConsulta> GetDetails(int purchaseId) => context.DetallesCompras.AsNoTracking()
        .Where(d => d.ID_Compra == purchaseId)
        .Join(context.Productos.AsNoTracking(), d => d.ID_Producto, p => p.ID_Producto,
            (d, p) => new { Detail = d, Product = p.Producto })
        .Join(context.Presentaciones.AsNoTracking(), x => x.Detail.ID_Presentacion, p => p.ID_Presentacion,
            (x, p) => new DetalleCompraConsulta(x.Detail.ID_Producto, x.Detail.ID_Presentacion, x.Product, p.Presentacion,
                x.Detail.Cantidad_Por_Presentacion, x.Detail.Cantidad, x.Detail.Precio_Compra, x.Detail.Subtotal))
        .ToList();

    public List<ProductoCompraConsulta> GetProductCatalog()
    {
        var products = context.Productos.AsNoTracking()
            .Include(p => p.Categoria)
            .Where(p => p.ID_Estado == EstadoIds.Activo)
            .ToList();
        var presentations = context.Presentaciones.AsNoTracking()
            .Where(p => p.ID_Estado == EstadoIds.Activo)
            .ToList();
        var inventory = context.Inventario.AsNoTracking().ToDictionary(i => i.ID_Producto, i => i.Stock_Unidades);
        var lastPrices = context.DetallesCompras.AsNoTracking()
            .Join(context.Compras.AsNoTracking(), d => d.ID_Compra, c => c.ID_Compra,
                (d, c) => new { d.ID_Producto, d.ID_Presentacion, d.Precio_Compra, c.Fecha })
            .AsEnumerable()
            .GroupBy(x => (x.ID_Producto, x.ID_Presentacion))
            .ToDictionary(g => g.Key, g => (decimal?)g.OrderByDescending(x => x.Fecha).First().Precio_Compra);

        return products.SelectMany(product =>
        {
            var productPresentations = presentations.Where(p => p.ID_Producto == product.ID_Producto).ToList();
            if (productPresentations.Count == 0)
                return new[] { new ProductoCompraConsulta(product.ID_Producto, null, product.Producto, product.Categoria?.Categoria ?? string.Empty, "Sin presentación", inventory.GetValueOrDefault(product.ID_Producto), product.Stock_Minimo, null) };

            return productPresentations.Select(p => new ProductoCompraConsulta(product.ID_Producto, p.ID_Presentacion, product.Producto,
                product.Categoria?.Categoria ?? string.Empty, p.Presentacion, inventory.GetValueOrDefault(product.ID_Producto),
                product.Stock_Minimo, lastPrices.GetValueOrDefault((product.ID_Producto, p.ID_Presentacion))));
        }).ToList();
    }

    public int Save(int supplierId, int userId, DateTime date, string? notes, IReadOnlyCollection<DetalleCompra> lines)
    {
        if (supplierId <= 0) throw new ArgumentException("Seleccione un proveedor.");
        if (userId <= 0) throw new ArgumentException("No se encontró el usuario actual.");
        if (lines.Count == 0) throw new ArgumentException("Agregue al menos un detalle de compra.");
        if (lines.Any(line => line.Quantity <= 0 || line.UnitsPerPresentation <= 0 || line.Price <= 0))
            throw new ArgumentException("Los valores del detalle de compra no son válidos.");
        if (!context.Proveedores.Any(s => s.ID_Proveedor == supplierId && s.ID_Estado == EstadoIds.Activo)) throw new InvalidOperationException("El proveedor no existe o está inactivo.");

        using var transaction = context.Database.BeginTransaction();
        var purchase = new ComprasEntity { ID_Proveedor = supplierId, ID_Usuario = userId, Fecha = date, Observaciones = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(), Total = lines.Sum(l => l.Subtotal) };
        context.Compras.Add(purchase);
        context.SaveChanges();

        foreach (var line in lines)
        {
            context.DetallesCompras.Add(new Detalle_ComprasEntity
            {
                ID_Compra = purchase.ID_Compra, ID_Producto = line.ProductId, ID_Presentacion = line.PresentationId,
                Cantidad_Por_Presentacion = line.UnitsPerPresentation, Cantidad = line.Quantity,
                Precio_Compra = line.Price, Subtotal = line.Subtotal
            });

            var inventory = context.Inventario.Local.FirstOrDefault(i => i.ID_Producto == line.ProductId)
                ?? context.Inventario.FirstOrDefault(i => i.ID_Producto == line.ProductId);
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

    public void Cancel(int purchaseId)
    {
        using var transaction = context.Database.BeginTransaction();
        var purchase = context.Compras.FirstOrDefault(c => c.ID_Compra == purchaseId)
            ?? throw new InvalidOperationException("La compra ya no existe.");
        var details = context.DetallesCompras.Where(d => d.ID_Compra == purchaseId).ToList();
        var productIds = details.Select(d => d.ID_Producto).Distinct().ToList();
        var products = context.Productos.Where(p => productIds.Contains(p.ID_Producto)).ToDictionary(p => p.ID_Producto, p => p.Producto);
        var inventories = context.Inventario.Where(i => productIds.Contains(i.ID_Producto)).ToDictionary(i => i.ID_Producto);

        foreach (var total in details.GroupBy(d => d.ID_Producto).Select(g => new { ProductId = g.Key, Units = g.Sum(d => d.Unidades_Totales) }))
        {
            var currentStock = inventories.TryGetValue(total.ProductId, out var inventory) ? inventory.Stock_Unidades : 0;
            if (currentStock < total.Units)
            {
                var name = products.GetValueOrDefault(total.ProductId, $"ID {total.ProductId}");
                throw new InvalidOperationException($"No se puede cancelar la compra porque el producto '{name}' quedaría con stock negativo. Stock actual: {currentStock}; unidades a restar: {total.Units}.");
            }
        }

        foreach (var total in details.GroupBy(d => d.ID_Producto).Select(g => new { ProductId = g.Key, Units = g.Sum(d => d.Unidades_Totales) }))
        {
            inventories[total.ProductId].Stock_Unidades -= total.Units;
            inventories[total.ProductId].Fecha_Actualizacion = DateTime.Now;
        }

        var movements = context.MovimientosInventario.Where(m => m.ID_Compra == purchaseId).ToList();
        context.MovimientosInventario.RemoveRange(movements);
        context.DetallesCompras.RemoveRange(details);
        context.Compras.Remove(purchase);
        context.SaveChanges();
        transaction.Commit();
    }
}

public sealed record DetalleCompra(int ProductId, int PresentationId, string ProductName, string PresentationName, int UnitsPerPresentation, int Quantity, decimal Price)
{
    public int TotalUnits => UnitsPerPresentation * Quantity;
    public decimal Subtotal => Quantity * Price;
}

public sealed record CompraResumen(int ID_Compra, string Proveedor, DateTime Fecha, decimal Total, string? Observaciones);
public sealed record CompraCabecera(int ID_Compra, int ID_Proveedor, string Proveedor, DateTime Fecha, string? Observaciones);
public sealed record DetalleCompraConsulta(int ProductId, int PresentationId, string ProductName, string PresentationName, int UnitsPerPresentation, int Quantity, decimal Price, decimal Subtotal)
{
    public int TotalUnits => UnitsPerPresentation * Quantity;
}
public sealed record ProductoCompraConsulta(int ID_Producto, int? ID_Presentacion, string Producto, string Categoria, string Presentacion, int StockActual, int StockMinimo, decimal? UltimoPrecioCompra);
