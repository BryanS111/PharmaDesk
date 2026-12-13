using FarmaDesk.BusinessLogic;
using FarmaDesk.DataAccess;
using FarmaDesk.Entity;
using FarmaDesk.Desktop.UI;

namespace FarmaDesk.Desktop.Forms;

public partial class CustomerForm : Form
{
    private int? customerId;
    public CustomerForm()
    {
        InitializeComponent();
        BuildModernLayout();
        ConfigureGrid();
        cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbEstado.Items.Clear();
        cmbEstado.Items.AddRange(["ACTIVO", "INACTIVO"]);
        Load += (_, _) => { LoadCustomers(); ClearForm(); };
        btnNuevo.Click += (_, _) => ClearForm(); btnLimpiar.Click += (_, _) => ClearForm();
        btnGuardar.Click += SaveCustomer; btnEliminar.Click += DeactivateCustomer;
        dataGrid_Presentacion.CellClick += SelectCustomer;
    }
    private static AppDBContext CreateContext() => new AppDBContextFactory().CreateDbContext([]);

    private void BuildModernLayout()
    {
        BackColor = Color.FromArgb(248, 250, 252);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        MinimumSize = new Size(900, 620);
        Controls.Clear();

        btnNuevo.Text = "Nuevo";
        btnNuevo.Size = new Size(110, 34);
        btnNuevo.Variant = ButtonVariant.Primary;
        btnGuardar.Text = "Guardar";
        btnGuardar.Size = new Size(110, 34);
        btnGuardar.Variant = ButtonVariant.Success;
        btnLimpiar.Text = "Limpiar";
        btnLimpiar.Size = new Size(110, 34);
        btnLimpiar.Variant = ButtonVariant.Secondary;
        btnEliminar.Text = "Desactivar";
        btnEliminar.Size = new Size(125, 34);
        btnEliminar.Variant = ButtonVariant.Danger;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(16),
            BackColor = Color.Transparent
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 286));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var header = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        header.Controls.Add(new Label
        {
            Text = "Clientes",
            AutoSize = true,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Location = new Point(0, 0)
        });
        root.Controls.Add(header, 0, 0);

        var formCard = new ModernGroupBox { Dock = DockStyle.Fill, Padding = new Padding(14) };
        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 4,
            BackColor = Color.Transparent
        };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        fields.Controls.Add(CreateFieldBlock(label1, txtProducto), 0, 0);
        fields.Controls.Add(CreateFieldBlock(label2, textPresentacion), 1, 0);
        fields.Controls.Add(CreateFieldBlock(label4, textBox1), 0, 1);
        fields.Controls.Add(CreateFieldBlock(label3, textBox2), 1, 1);
        var addressBlock = CreateFieldBlock(label5, txtDireccion);
        fields.Controls.Add(addressBlock, 0, 2);
        fields.SetColumnSpan(addressBlock, 2);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 5, 0, 0)
        };
        actions.Controls.Add(btnEliminar);
        actions.Controls.Add(btnLimpiar);
        actions.Controls.Add(btnGuardar);
        actions.Controls.Add(btnNuevo);
        fields.Controls.Add(CreateFieldBlock(label7, cmbEstado), 0, 3);
        fields.Controls.Add(actions, 1, 3);
        formCard.Controls.Add(fields);

        var historyCard = new ModernGroupBox { Dock = DockStyle.Fill, Padding = new Padding(8) };
        dataGrid_Presentacion.Dock = DockStyle.Fill;
        dataGrid_Presentacion.Margin = new Padding(0);
        historyCard.Controls.Add(dataGrid_Presentacion);

        root.Controls.Add(formCard, 0, 1);
        root.Controls.Add(historyCard, 0, 2);
        Controls.Add(root);
    }

    private static TableLayoutPanel CreateFieldBlock(Label label, Control control)
    {
        label.AutoSize = false;
        label.Dock = DockStyle.Fill;
        label.Font = new Font("Segoe UI", 9.5F);
        label.ForeColor = Color.FromArgb(71, 85, 105);
        label.TextAlign = ContentAlignment.MiddleLeft;
        label.Margin = new Padding(2, 0, 2, 2);
        control.Dock = DockStyle.Fill;
        control.Margin = new Padding(0, 0, 12, 6);

        var block = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 8, 0),
            Padding = new Padding(0, 0, 0, 2)
        };
        block.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        block.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        block.Controls.Add(label, 0, 0);
        block.Controls.Add(control, 0, 1);
        return block;
    }
    private void ConfigureGrid()
    {
        dataGrid_Presentacion.AutoGenerateColumns = false; dataGrid_Presentacion.AllowUserToAddRows = false;
        dataGrid_Presentacion.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGrid_Presentacion.Theme = GridTheme.TealClean;
        dataGrid_Presentacion.ReadOnly = true;
        dataGrid_Presentacion.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        ID.DataPropertyName = nameof(CustomerRow.ID_Cliente); Nombre.DataPropertyName = nameof(CustomerRow.Nombre);
        Apellido.DataPropertyName = nameof(CustomerRow.Apellido); Telefono.DataPropertyName = nameof(CustomerRow.Telefono);
        Documento.DataPropertyName = nameof(CustomerRow.Documento); Direccion.DataPropertyName = nameof(CustomerRow.Direccion); Estado.DataPropertyName = nameof(CustomerRow.Estado);
    }
    private void LoadCustomers()
    {
        try { using var db = CreateContext(); dataGrid_Presentacion.DataSource = new CustomerRepository(db).GetAll().Select(c => new CustomerRow(c.ID_Cliente, c.Nombre, c.Apellido, c.Telefono, c.Documento, c.Direccion, c.Estado.Estado, c.ID_Estado)).ToList(); }
        catch (Exception ex) { ShowError(ex); }
    }
    private void SaveCustomer(object? sender, EventArgs e)
    {
        try
        {
            var entity = new Customer { ID_Cliente = customerId ?? 0, Nombre = txtProducto.Text.Trim(), Apellido = textPresentacion.Text.Trim(), Telefono = textBox1.Text.Trim(), Documento = textBox2.Text.Trim(), Direccion = txtDireccion.Text.Trim(), ID_Estado = cmbEstado.SelectedItem?.ToString() == "INACTIVO" ? EstadoIds.Inactivo : EstadoIds.Activo };
            using var db = CreateContext(); var service = new CustomerRepository(db);
            if (customerId.HasValue) service.Update(entity); else service.Insert(entity);
            MessageBox.Show("Cliente guardado correctamente.", "Clientes", MessageBoxButtons.OK, MessageBoxIcon.Information); LoadCustomers(); ClearForm();
        }
        catch (Exception ex) { ShowError(ex); }
    }
    private void SelectCustomer(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dataGrid_Presentacion.Rows[e.RowIndex].DataBoundItem is not CustomerRow row) return;
        customerId = row.ID_Cliente; txtProducto.Text = row.Nombre; textPresentacion.Text = row.Apellido; textBox1.Text = row.Telefono; textBox2.Text = row.Documento; txtDireccion.Text = row.Direccion; cmbEstado.SelectedItem = row.Estado;
    }
    private void DeactivateCustomer(object? sender, EventArgs e)
    {
        if (!customerId.HasValue) { MessageBox.Show("Seleccione un cliente para desactivarlo.", "Clientes", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (MessageBox.Show("¿Desea desactivar el cliente seleccionado?", "Clientes", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try { using var db = CreateContext(); new CustomerRepository(db).Deactivate(customerId.Value); LoadCustomers(); ClearForm(); }
        catch (Exception ex) { ShowError(ex); }
    }
    private void ClearForm()
    {
        customerId = null; txtProducto.Clear(); textPresentacion.Clear(); textBox1.Clear(); textBox2.Clear(); txtDireccion.Clear(); cmbEstado.SelectedItem = "ACTIVO"; dataGrid_Presentacion.ClearSelection();
    }
    private sealed record CustomerRow(int ID_Cliente, string Nombre, string Apellido, string Telefono, string Documento, string Direccion, string Estado, int ID_Estado);
    private static void ShowError(Exception ex) => MessageBox.Show(ex.GetBaseException().Message, "Clientes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
