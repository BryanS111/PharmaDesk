using FarmaDesk.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace FarmaDesk.BusinessLogic;

public sealed record DashboardSummary(
    decimal TotalSalesToday,
    int ActiveProductCount,
    int LowStockProductCount,
    bool HasOpenCashRegister);

public sealed class DashboardRepository
{
    private readonly AppDBContext context;

    public DashboardRepository(AppDBContext context) => this.context = context;

    public DashboardSummary GetSummary(int userId, DateTime currentDate)
    {
        var startOfDay = currentDate.Date;
        var startOfNextDay = startOfDay.AddDays(1);

        var totalSalesToday = context.Ventas
            .AsNoTracking()
            .Where(sale => sale.Fecha >= startOfDay && sale.Fecha < startOfNextDay)
            .Select(sale => (decimal?)sale.Total)
            .Sum() ?? 0m;

        var activeProductCount = context.Productos
            .AsNoTracking()
            .Count(product => product.ID_Estado == EstadoIds.Activo);

        var lowStockProductCount = (
            from product in context.Productos.AsNoTracking()
            join inventory in context.Inventario.AsNoTracking()
                on product.ID_Producto equals inventory.ID_Producto into inventoryGroup
            from inventory in inventoryGroup.DefaultIfEmpty()
            where product.ID_Estado == EstadoIds.Activo &&
                  (inventory == null || inventory.Stock_Unidades <= product.Stock_Minimo)
            select product.ID_Producto).Count();

        var hasOpenCashRegister = context.Cajas
            .AsNoTracking()
            .Any(cash => cash.ID_Usuario == userId &&
                         cash.Fecha_Cierre == null &&
                         cash.ID_Estado == EstadoIds.Abierta);

        return new DashboardSummary(
            totalSalesToday,
            activeProductCount,
            lowStockProductCount,
            hasOpenCashRegister);
    }
}
