using FarmaDesk.BusinessLogic;
using FarmaDesk.DataAccess;
using FarmaDesk.Entity;
using System.Globalization;

namespace FarmaDesk.Desktop.Forms;

public class VentasForm : Form
{
    private readonly int currentUserId;
    private readonly ComboBox customerCombo = new();
    private readonly ComboBox presentationCombo = new();
    private readonly NumericUpDown quantityInput = new();
    private readonly TextBox discountInput = new();
    private readonly DataGridView cartGrid = new();
    private readonly Label subtotalLabel = new();
    private readonly Label totalLabel = new();
    private readonly List<CartLine> cart = [];
    private List<SaleProductOption> productOptions = [];

    public VentasForm(int currentUserId)
    {
        this.currentUserId = currentUserId;
        Text = "Ventas";
        InitializeLayout();
        Load += (_, _) => LoadSaleData();
    }

    private void InitializeLayout()
    {
        var main = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(12) };
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        main.RowStyles.Add(new RowStyle(SizeType.Absolute, 75));

        var customerPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        customerPanel.Controls.Add(new Label { Text = "Cliente", AutoSize = true, Margin = new Padding(3, 8, 3, 3) });
        customerCombo.Width = 300;
        customerCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        customerPanel.Controls.Add(customerCombo);
        customerPanel.Controls.Add(new Label { Text = "Descuento", AutoSize = true, Margin = new Padding(25, 8, 3, 3) });
        discountInput.Width = 100;
        discountInput.Text = "0";
        discountInput.TextChanged += (_, _) => UpdateTotals();
        customerPanel.Controls.Add(discountInput);
        main.Controls.Add(customerPanel, 0, 0);

        var productPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        productPanel.Controls.Add(new Label { Text = "Presentación", AutoSize = true, Margin = new Padding(3, 8, 3, 3) });
        presentationCombo.Width = 430;
        presentationCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        productPanel.Controls.Add(presentationCombo);
        productPanel.Controls.Add(new Label { Text = "Cantidad", AutoSize = true, Margin = new Padding(15, 8, 3, 3) });
        quantityInput.Minimum = 1;
        quantityInput.Maximum = 100000;
        quantityInput.Value = 1;
        productPanel.Controls.Add(quantityInput);
        var addButton = new Button { Text = "Agregar", AutoSize = true };
        addButton.Click += (_, _) => AddLine();
        productPanel.Controls.Add(addButton);
        main.Controls.Add(productPanel, 0, 1);

        ConfigureCartGrid();
        main.Controls.Add(cartGrid, 0, 2);

        var footer = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, AutoSize = true };
        var saveButton = new Button { Text = "Registrar venta", AutoSize = true };
        saveButton.Click += (_, _) => SaveSale();
        var clearButton = new Button { Text = "Limpiar", AutoSize = true };
        clearButton.Click += (_, _) => ClearSale();
        totalLabel.AutoSize = true;
        totalLabel.Font = new Font(Font, FontStyle.Bold);
        totalLabel.Margin = new Padding(20, 8, 3, 3);
        subtotalLabel.AutoSize = true;
        subtotalLabel.Margin = new Padding(20, 8, 3, 3);
        footer.Controls.Add(saveButton);
        footer.Controls.Add(clearButton);
        footer.Controls.Add(totalLabel);
        footer.Controls.Add(subtotalLabel);
        main.Controls.Add(footer, 0, 3);

        Controls.Add(main);
        UpdateTotals();
    }

    private void ConfigureCartGrid()
    {
        cartGrid.Dock = DockStyle.Fill;
        cartGrid.AllowUserToAddRows = false;
        cartGrid.AllowUserToDeleteRows = false;
        cartGrid.ReadOnly = true;
        cartGrid.AutoGenerateColumns = false;
        cartGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        cartGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Presentación", DataPropertyName = nameof(CartLine.Description), AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        cartGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Cantidad", DataPropertyName = nameof(CartLine.Quantity), Width = 80 });
        cartGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Precio", DataPropertyName = nameof(CartLine.UnitPrice), Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
        cartGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Subtotal", DataPropertyName = nameof(CartLine.Subtotal), Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
        cartGrid.CellDoubleClick += (_, args) =>
        {
            if (args.RowIndex >= 0 && args.RowIndex < cart.Count)
            {
                cart.RemoveAt(args.RowIndex);
                RefreshCart();
            }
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
        if (!TryAmount(discountInput.Text, out var discount))
        {
            MessageBox.Show("Ingrese un descuento válido.", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var context = CreateContext();
            var customerId = customerCombo.SelectedItem is CustomerOption customer ? customer.Id : null;
            var lines = cart.Select(line => new SaleLineRequest(line.PresentationId, line.Quantity)).ToList();
            var total = new SaleRepository(context).RegisterSale(currentUserId, customerId, discount, lines);
            MessageBox.Show($"Venta registrada correctamente. Total: {total:C2}", "Ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearSale();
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

    private void RefreshCart()
    {
        cartGrid.DataSource = null;
        cartGrid.DataSource = cart;
        UpdateTotals();
    }

    private void UpdateTotals()
    {
        var subtotal = cart.Sum(line => line.Subtotal);
        var discount = TryAmount(discountInput.Text, out var parsedDiscount) ? parsedDiscount : 0;
        subtotalLabel.Text = $"Subtotal: {subtotal:C2}";
        totalLabel.Text = $"Total: {Math.Max(0, subtotal - discount):C2}";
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
