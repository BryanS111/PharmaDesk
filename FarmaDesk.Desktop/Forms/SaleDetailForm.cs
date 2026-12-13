using FarmaDesk.BusinessLogic;
using FarmaDesk.DataAccess;
using FarmaDesk.Desktop.UI;

namespace FarmaDesk.Desktop.Forms;

public sealed class SaleDetailForm : Form
{
    private readonly SaleHistoryRow sale;
    private readonly ModernDataGridView detailsGrid = new();

    public SaleDetailForm(SaleHistoryRow sale)
    {
        this.sale = sale;
        Text = $"Detalle de venta #{sale.SaleId}";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.FromArgb(248, 250, 252);
        Font = new Font("Segoe UI", 9.5F);
        ClientSize = new Size(760, 430);
        InitializeLayout();
        LoadDetails();
    }

    private void InitializeLayout()
    {
        var main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(16) };
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        var summary = new Label
        {
            Dock = DockStyle.Fill,
            Text = $"Venta #{sale.SaleId}   Fecha: {sale.Date:g}\nCliente: {sale.Customer}   Usuario: {sale.User}   Total: {sale.Total:C2}   Descuento: {sale.Discount:C2}",
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            ForeColor = Color.FromArgb(51, 65, 85),
            Padding = new Padding(0, 4, 0, 0)
        };
        main.Controls.Add(summary, 0, 0);

        detailsGrid.Dock = DockStyle.Fill;
        detailsGrid.ReadOnly = true;
        detailsGrid.Theme = GridTheme.TealClean;
        detailsGrid.AutoGenerateColumns = false;
        detailsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        detailsGrid.AllowUserToAddRows = false;
        detailsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Producto", DataPropertyName = nameof(SaleDetailRow.Product), AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        detailsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Presentación", DataPropertyName = nameof(SaleDetailRow.Presentation), Width = 135 });
        detailsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cantidad", DataPropertyName = nameof(SaleDetailRow.Quantity), Width = 75 });
        detailsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Unidades", DataPropertyName = nameof(SaleDetailRow.TotalUnits), Width = 75 });
        detailsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Precio", DataPropertyName = nameof(SaleDetailRow.UnitPrice), Width = 90, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
        detailsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Subtotal", DataPropertyName = nameof(SaleDetailRow.Subtotal), Width = 95, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
        main.Controls.Add(detailsGrid, 0, 1);

        var closeButton = new ModernButton { Text = "Cerrar", Variant = ButtonVariant.Secondary, Anchor = AnchorStyles.Right, Size = new Size(100, 32) };
        closeButton.Click += (_, _) => Close();
        main.Controls.Add(closeButton, 0, 2);
        Controls.Add(main);
    }

    private void LoadDetails()
    {
        using var context = new AppDBContextFactory().CreateDbContext([]);
        detailsGrid.DataSource = new SaleRepository(context).GetSaleDetails(sale.SaleId);
    }
}
