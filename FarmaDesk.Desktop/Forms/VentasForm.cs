using FarmaDesk.BusinessLogic;
using FarmaDesk.DataAccess;
using FarmaDesk.Desktop.UI;
using FarmaDesk.Entity;
using System.Globalization;

namespace FarmaDesk.Desktop.Forms;

public class VentasForm : Form
{
    private readonly int currentUserId;
    private readonly ModernComboBox customerCombo = new();
    private readonly ModernComboBox presentationCombo = new();
    private readonly NumericUpDown quantityInput = new();
    private readonly ModernTextBox discountInput = new();
    private readonly ModernDataGridView cartGrid = new();
    private readonly Label subtotalLabel = new();
    private readonly Label discountAmountLabel = new();
    private readonly Label totalLabel = new();
    private readonly ModernDataGridView historyGrid = new();
    private readonly ModernButton detailButton = new() { Text = "Detalle de venta", Variant = ButtonVariant.Secondary, Enabled = false };
    private readonly List<CartLine> cart = [];
    private List<SaleProductOption> productOptions = [];
    private int? selectedSaleId;

    public VentasForm(int currentUserId)
    {
        this.currentUserId = currentUserId;
        Text = "Ventas";
        BackColor = Color.FromArgb(248, 250, 252);
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(900, 650);
        InitializeLayout();
        Load += (_, _) => LoadSaleData();
    }

    private void InitializeLayout()
    {
        var main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6, Padding = new Padding(12) };
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 75));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 65));

        var header = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        header.Controls.Add(new Label
        {
            Text = "Registro de ventas",
            AutoSize = true,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Location = new Point(0, 0)
        });
        main.Controls.Add(header, 0, 0);

        var customerPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, BackColor = Color.White, Padding = new Padding(12) };
        customerPanel.Controls.Add(new Label { Text = "Cliente", AutoSize = true, Margin = new Padding(3, 8, 3, 3) });
        customerCombo.Width = 300;
        customerCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        customerPanel.Controls.Add(customerCombo);
        customerPanel.Controls.Add(new ModernLabel { Text = "Descuento (%)", Margin = new Padding(25, 8, 3, 3) });
        discountInput.Width = 100;
        discountInput.Height = 30;
        discountInput.Text = "0";
        discountInput.Placeholder = "0 - 100";
        discountInput.TextChanged += (_, _) => UpdateTotals();
        customerPanel.Controls.Add(discountInput);
        var customerCard = new ModernGroupBox { Dock = DockStyle.Fill, Padding = new Padding(0) };
        customerCard.Controls.Add(customerPanel);
        main.Controls.Add(customerCard, 0, 1);

        var productPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, BackColor = Color.White, Padding = new Padding(12) };
        productPanel.Controls.Add(new Label { Text = "Presentación", AutoSize = true, Margin = new Padding(3, 8, 3, 3) });
        presentationCombo.Width = 430;
        presentationCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        productPanel.Controls.Add(presentationCombo);
        productPanel.Controls.Add(new ModernLabel { Text = "Cantidad", Margin = new Padding(15, 8, 3, 3) });
        quantityInput.Minimum = 1;
        quantityInput.Maximum = 100000;
        quantityInput.Value = 1;
        productPanel.Controls.Add(quantityInput);
        var addButton = new ModernButton { Text = "Agregar", Size = new Size(100, 32) };
        addButton.Click += (_, _) => AddLine();
        productPanel.Controls.Add(addButton);
        var productCard = new ModernGroupBox { Dock = DockStyle.Fill, Padding = new Padding(0) };
        productCard.Controls.Add(productPanel);
        main.Controls.Add(productCard, 0, 2);

        ConfigureCartGrid();
        var cartCard = new ModernGroupBox { Dock = DockStyle.Fill, Padding = new Padding(8) };
        cartCard.Controls.Add(cartGrid);
        main.Controls.Add(cartCard, 0, 3);

        var footer = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, AutoSize = true, BackColor = Color.Transparent, Padding = new Padding(0, 10, 0, 0) };
        var saveButton = new ModernButton { Text = "Registrar venta", Variant = ButtonVariant.Success, Size = new Size(165, 34) };
        saveButton.Click += (_, _) => SaveSale();
        var clearButton = new ModernButton { Text = "Limpiar", Variant = ButtonVariant.Secondary, Size = new Size(100, 34) };
        clearButton.Click += (_, _) => ClearSale();
        totalLabel.AutoSize = true;
        totalLabel.Font = new Font(Font, FontStyle.Bold);
        totalLabel.Margin = new Padding(20, 8, 3, 3);
        discountAmountLabel.AutoSize = true;
        discountAmountLabel.Margin = new Padding(20, 8, 3, 3);
        subtotalLabel.AutoSize = true;
        subtotalLabel.Margin = new Padding(20, 8, 3, 3);
        footer.Controls.Add(saveButton);
        footer.Controls.Add(clearButton);
        footer.Controls.Add(totalLabel);
        footer.Controls.Add(discountAmountLabel);
        footer.Controls.Add(subtotalLabel);
        main.Controls.Add(footer, 0, 4);

        var historyPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(0, 8, 0, 0) };
        historyPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        historyPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var historyHeader = new Panel { Dock = DockStyle.Fill };
        historyHeader.Controls.Add(new Label { Text = "Historial de ventas", AutoSize = true, Font = new Font("Segoe UI", 12F, FontStyle.Bold), Location = new Point(0, 6) });
        detailButton.Size = new Size(175, 32);
        detailButton.Dock = DockStyle.Right;
        detailButton.Click += (_, _) => OpenSaleDetails();
        historyHeader.Controls.Add(detailButton);
        historyPanel.Controls.Add(historyHeader, 0, 0);
        ConfigureHistoryGrid();
        historyPanel.Controls.Add(historyGrid, 0, 1);
        main.Controls.Add(historyPanel, 0, 5);

        Controls.Add(main);
        UpdateTotals();
    }

    private void ConfigureCartGrid()
    {
        cartGrid.Dock = DockStyle.Fill;
        cartGrid.AllowUserToAddRows = false;
        cartGrid.AllowUserToDeleteRows = false;
        cartGrid.ReadOnly = true;
        cartGrid.Theme = GridTheme.TealClean;
        cartGrid.AutoGenerateColumns = false;
        cartGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        cartGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Presentación", DataPropertyName = nameof(CartLine.Description), AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        cartGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cantidad", DataPropertyName = nameof(CartLine.Quantity), Width = 80 });
        cartGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Precio", DataPropertyName = nameof(CartLine.UnitPrice), Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
        cartGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Subtotal", DataPropertyName = nameof(CartLine.Subtotal), Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
        cartGrid.Columns.Add(new DataGridViewImageColumn
        {
            HeaderText = string.Empty,
            Name = "deleteLine",
            Image = Properties.Resources.eliminar,
            ImageLayout = DataGridViewImageCellLayout.Zoom,
            Width = 42,
            ReadOnly = true,
            Resizable = DataGridViewTriState.False
        });
        cartGrid.CellContentClick += (_, args) =>
        {
            if (args.RowIndex < 0 || args.ColumnIndex < 0 ||
                cartGrid.Columns[args.ColumnIndex].Name != "deleteLine")
                return;

            if (cartGrid.Rows[args.RowIndex].DataBoundItem is CartLine line)
            {
                cart.Remove(line);
                RefreshCart();
            }
        };
    }

    private void ConfigureHistoryGrid()
    {
        historyGrid.Dock = DockStyle.Fill;
        historyGrid.ReadOnly = true;
        historyGrid.AutoGenerateColumns = false;
        historyGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        historyGrid.AllowUserToAddRows = false;
        historyGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = nameof(SaleHistoryRow.SaleId), Width = 55 });
        historyGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Fecha", DataPropertyName = nameof(SaleHistoryRow.Date), Width = 140, DefaultCellStyle = new DataGridViewCellStyle { Format = "g" } });
        historyGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cliente", DataPropertyName = nameof(SaleHistoryRow.Customer), AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        historyGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Usuario", DataPropertyName = nameof(SaleHistoryRow.User), Width = 130 });
        historyGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Descuento", DataPropertyName = nameof(SaleHistoryRow.Discount), Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
        historyGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Total", DataPropertyName = nameof(SaleHistoryRow.Total), Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
        historyGrid.SelectionChanged += (_, _) =>
        {
            selectedSaleId = historyGrid.CurrentRow?.DataBoundItem is SaleHistoryRow row ? row.SaleId : null;
            detailButton.Enabled = selectedSaleId.HasValue;
        };
    }

    private static AppDBContext CreateContext() => new AppDBContextFactory().CreateDbContext([]);

    private void LoadSaleData()
    {
        try
        {
            using var context = CreateContext();
            var repository = new SaleRepository(context);
            if (!repository.HasOpenCashRegister(currentUserId))
                MessageBox.Show("Debe abrir una caja antes de registrar ventas.", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            var customers = repository.GetCustomers()
                .Select(customer => new CustomerOption(customer.ID_Cliente, $"{customer.Nombre} {customer.Apellido}"))
                .Prepend(new CustomerOption(null, "Consumidor final"))
                .ToList();
            customerCombo.DataSource = customers;
            customerCombo.DisplayMember = nameof(CustomerOption.Description);
            customerCombo.ValueMember = nameof(CustomerOption.Id);

            productOptions = repository.GetProductOptions();
            presentationCombo.DataSource = productOptions;
            presentationCombo.DisplayMember = nameof(SaleProductOption.Description);
            presentationCombo.ValueMember = nameof(SaleProductOption.PresentationId);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }

        LoadSalesHistory();
    }

    private void OpenSaleDetails()
    {
        if (!selectedSaleId.HasValue)
        {
            MessageBox.Show("Seleccione una venta para consultar su detalle.", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (historyGrid.CurrentRow?.DataBoundItem is not SaleHistoryRow sale)
            return;

        using var detailForm = new SaleDetailForm(sale);
        detailForm.ShowDialog(this);
    }

    private void AddLine()
    {
        if (presentationCombo.SelectedItem is not SaleProductOption option) return;

        var existing = cart.FirstOrDefault(line => line.PresentationId == option.PresentationId);
        if (existing is null)
        {
            cart.Add(new CartLine(option.PresentationId, option.Description, (int)quantityInput.Value, option.UnitPrice));
        }
        else
        {
            existing.Quantity += (int)quantityInput.Value;
        }

        RefreshCart();
    }

    private void SaveSale()
    {
        if (cart.Count == 0)
        {
            MessageBox.Show("Agregue al menos un producto a la venta.", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!TryPercentage(discountInput.Text, out var discountPercentage))
        {
            MessageBox.Show("Ingrese un porcentaje de descuento válido entre 0 y 100.", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var subtotal = cart.Sum(line => line.Subtotal);
        var discount = CalculateDiscount(subtotal, discountPercentage);

        try
        {
            using var context = CreateContext();
            var customerId = customerCombo.SelectedItem is CustomerOption customer ? customer.Id : null;
            var lines = cart.Select(line => new SaleLineRequest(line.PresentationId, line.Quantity)).ToList();
            var total = new SaleRepository(context).RegisterSale(currentUserId, customerId, discount, lines);
            MessageBox.Show($"Venta registrada correctamente. Total: {total:C2}", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearSale();
            LoadSalesHistory();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void ClearSale()
    {
        cart.Clear();
        discountInput.Text = "0";
        RefreshCart();
    }

    private void LoadSalesHistory()
    {
        try
        {
            using var context = CreateContext();
            historyGrid.DataSource = new SaleRepository(context).GetSalesHistory();
            selectedSaleId = null;
            detailButton.Enabled = false;
            historyGrid.ClearSelection();
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }

    private void RefreshCart()
    {
        cartGrid.DataSource = null;
        cartGrid.DataSource = cart;
        UpdateTotals();
    }

    private void UpdateTotals()
    {
        var subtotal = cart.Sum(line => line.Subtotal);
        var discountPercentage = TryPercentage(discountInput.Text, out var parsedPercentage) ? parsedPercentage : 0;
        var discount = CalculateDiscount(subtotal, discountPercentage);
        subtotalLabel.Text = $"Subtotal: {subtotal:C2}";
        discountAmountLabel.Text = $"Descuento: {discount:C2} ({discountPercentage:0.##}%)";
        totalLabel.Text = $"Total: {Math.Max(0, subtotal - discount):C2}";
    }

    private static decimal CalculateDiscount(decimal subtotal, decimal percentage) =>
        Math.Round(subtotal * percentage / 100m, 2, MidpointRounding.AwayFromZero);

    private static bool TryPercentage(string value, out decimal percentage)
    {
        var validNumber = TryAmount(value, out percentage);
        return validNumber && percentage >= 0m && percentage <= 100m;
    }

    private static bool TryAmount(string value, out decimal amount) =>
        decimal.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out amount) ||
        decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out amount);

    private static void ShowError(Exception ex) => MessageBox.Show(ex.GetBaseException().Message, "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private sealed record CustomerOption(int? Id, string Description);

    private sealed class CartLine(int presentationId, string description, int quantity, decimal unitPrice)
    {
        public int PresentationId { get; } = presentationId;
        public string Description { get; } = description;
        public int Quantity { get; set; } = quantity;
        public decimal UnitPrice { get; } = unitPrice;
        public decimal Subtotal => Quantity * UnitPrice;
    }
}
