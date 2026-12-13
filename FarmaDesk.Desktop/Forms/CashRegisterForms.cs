using FarmaDesk.BusinessLogic;
using FarmaDesk.DataAccess;
using FarmaDesk.Entity;
using FarmaDesk.Desktop.UI;
using System.Globalization;

namespace FarmaDesk.Desktop.Forms;

public partial class CashRegisterForms : Form
{
    private readonly int currentUserId;
    private readonly Label expectedCashLabel = new();
    private readonly Label userValueLabel = new();
    private readonly Label stateValueLabel = new();
    private readonly ModernButton newCashButton = new();
    private string currentUserName = "Sin usuario";
    private bool currentUserLoaded;
    private int? cashRegisterId;
    public CashRegisterForms(int currentUserId)
    {
        this.currentUserId = currentUserId;
        InitializeComponent();
        RecreateComboBoxes();
        btnNuevo.Size = new Size(125, 34);
        btnNuevo.Variant = ButtonVariant.Primary;
        btnGuardar.Size = new Size(135, 34);
        btnGuardar.Variant = ButtonVariant.Success;
        newCashButton.Text = "Nueva caja";
        newCashButton.Size = new Size(125, 34);
        newCashButton.Variant = ButtonVariant.Secondary;
        expectedCashLabel.AutoSize = true;
        expectedCashLabel.Location = new Point(318, 180);
        expectedCashLabel.ForeColor = Color.FromArgb(71, 85, 105);
        expectedCashLabel.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        Controls.Add(expectedCashLabel);
        BuildModernLayout();
        ConfigureGrid();
        cmbUsuario.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbUsuario.Enabled = false;
        cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbEstado.Items.Clear();
        cmbEstado.Items.AddRange(["ABIERTA", "CERRADA"]);
        cmbEstado.Enabled = false;
        ConfigureReadOnlyValue(userValueLabel);
        ConfigureReadOnlyValue(stateValueLabel);
        Load += (_, _) => { LoadUsers(); LoadCashRegisters(); InitializeCashState(); };
        btnNuevo.Click += OpenCashRegister;
        btnGuardar.Click += CloseCashRegister;
        newCashButton.Click += StartNewCashRegister;
        dgvProductos.CellClick += SelectCashRegister;
    }
    private static AppDBContext CreateContext() => new AppDBContextFactory().CreateDbContext([]);

    private void RecreateComboBoxes()
    {
        var oldUserCombo = cmbUsuario;
        var oldStateCombo = cmbEstado;
        oldUserCombo.Parent?.Controls.Remove(oldUserCombo);
        oldStateCombo.Parent?.Controls.Remove(oldStateCombo);
        oldUserCombo.Dispose();
        oldStateCombo.Dispose();

        cmbUsuario = new ModernComboBox
        {
            Name = "cmbUsuario",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Enabled = false,
            Dock = DockStyle.Fill,
            Margin = new Padding(0)
        };
        cmbUsuario.SelectedIndexChanged += cmbUsuario_SelectedIndexChanged;

        cmbEstado = new ModernComboBox
        {
            Name = "cmbEstado",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Enabled = false,
            Dock = DockStyle.Fill,
            Margin = new Padding(0)
        };
    }

    private void BuildModernLayout()
    {
        BackColor = Color.FromArgb(248, 250, 252);
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        MinimumSize = new Size(900, 600);
        Controls.Clear();

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(16),
            BackColor = Color.Transparent
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 292));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var header = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        header.Controls.Add(new Label
        {
            Text = "Control de caja",
            AutoSize = true,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Color.FromArgb(15, 23, 42),
            Location = new Point(0, 0)
        });
        root.Controls.Add(header, 0, 0);

        var detailsCard = new ModernGroupBox { Dock = DockStyle.Fill, Padding = new Padding(14) };
        var details = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 4,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 0, 0, 2)
        };
        details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        for (var i = 0; i < 3; i++) details.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        details.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        details.Controls.Add(CreateFieldBlock(label2, userValueLabel), 0, 0);
        details.Controls.Add(CreateFieldBlock(label1, dtpFechaApertura), 1, 0);
        details.Controls.Add(CreateFieldBlock(label3, txtMontoInicial), 0, 1);
        details.Controls.Add(CreateFieldBlock(label7, stateValueLabel), 1, 1);
        details.Controls.Add(CreateFieldBlock(label4, dtpFechaCierre), 0, 2);
        details.Controls.Add(CreateFieldBlock(label5, txtMontoFinal), 1, 2);

        var actions = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 7, 0, 0),
            WrapContents = false
        };
        expectedCashLabel.AutoSize = true;
        expectedCashLabel.Margin = new Padding(0, 9, 18, 0);
        actions.Controls.Add(btnGuardar);
        actions.Controls.Add(btnNuevo);
        actions.Controls.Add(newCashButton);
        actions.Controls.Add(expectedCashLabel);
        details.Controls.Add(actions, 0, 3);
        details.SetColumnSpan(actions, 2);
        detailsCard.Controls.Add(details);

        var historyCard = new ModernGroupBox { Dock = DockStyle.Fill, Padding = new Padding(8) };
        dgvProductos.Dock = DockStyle.Fill;
        dgvProductos.Margin = new Padding(0);
        historyCard.Controls.Add(dgvProductos);
        root.Controls.Add(detailsCard, 0, 1);
        root.Controls.Add(historyCard, 0, 2);
        Controls.Add(root);
    }

    private static TableLayoutPanel CreateFieldBlock(Label label, Control control)
    {
        label.AutoSize = false;
        label.Dock = DockStyle.Fill;
        label.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        label.ForeColor = Color.FromArgb(71, 85, 105);
        label.Margin = new Padding(2, 0, 2, 2);
        label.TextAlign = ContentAlignment.MiddleLeft;

        control.Dock = DockStyle.Fill;
        control.Margin = new Padding(0, 0, 12, 4);

        var block = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 8, 0),
            Padding = new Padding(0, 0, 0, 8)
        };
        block.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        block.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        block.Controls.Add(label, 0, 0);
        block.Controls.Add(control, 0, 1);
        return block;
    }

    private static void ConfigureReadOnlyValue(Label valueLabel)
    {
        valueLabel.AutoSize = false;
        valueLabel.Dock = DockStyle.Fill;
        valueLabel.BackColor = Color.White;
        valueLabel.BorderStyle = BorderStyle.FixedSingle;
        valueLabel.Font = new Font("Segoe UI", 9.5F);
        valueLabel.ForeColor = Color.FromArgb(30, 41, 59);
        valueLabel.Padding = new Padding(8, 0, 8, 0);
        valueLabel.TextAlign = ContentAlignment.MiddleLeft;
    }
    private void ConfigureGrid()
    {
        dgvProductos.Dock = DockStyle.Fill; dgvProductos.AutoGenerateColumns = false; dgvProductos.AllowUserToAddRows = false; dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; dgvProductos.Margin = new Padding(0); dgvProductos.Location = Point.Empty;
        dgvProductos.Theme = GridTheme.TealClean;
        ID.DataPropertyName = nameof(CashRow.ID_Caja); Usuario.DataPropertyName = nameof(CashRow.Usuario); Apertura.DataPropertyName = nameof(CashRow.Fecha_Apertura); Cierre.DataPropertyName = nameof(CashRow.Fecha_Cierre); MontoInicial.DataPropertyName = nameof(CashRow.Monto_Inicial); MontoFinal.DataPropertyName = nameof(CashRow.Monto_Final); Estado.DataPropertyName = nameof(CashRow.Estado); MontoInicial.DefaultCellStyle.Format = "C2"; MontoFinal.DefaultCellStyle.Format = "C2";
    }
    private void LoadUsers()
    {
        try
        {
            using var db = CreateContext();
            var usuarioActual = new CashRegisterRepository(db).GetUsers()
                .Where(u => u.ID_Usuario == currentUserId)
                .ToList();

            currentUserName = usuarioActual.FirstOrDefault()?.Nombre ?? "Sin usuario";
            currentUserLoaded = usuarioActual.Count == 1;

            cmbUsuario.DataSource = usuarioActual;
            cmbUsuario.DisplayMember = nameof(User.Nombre);
            cmbUsuario.ValueMember = nameof(User.ID_Usuario);
            cmbUsuario.SelectedValue = currentUserId;
            userValueLabel.Text = currentUserName;
        }
        catch (Exception ex) { ShowError(ex); }
    } 
    private void LoadCashRegisters()
    {
        try { using var db = CreateContext(); dgvProductos.DataSource = new CashRegisterRepository(db).GetAll().Select(c => new CashRow(c.ID_Caja, c.User.Nombre, c.Fecha_Apertura, c.Fecha_Cierre, c.Monto_Inicial, c.Monto_Final, c.Estado.Estado, c.ID_Usuario)).ToList(); }
        catch (Exception ex) { ShowError(ex); }
    }
    private void InitializeCashState()
    {
        PrepareOpening();
        try
        {
            using var db = CreateContext();
            var openCashRegister = new CashRegisterRepository(db).GetOpenByUser(currentUserId);
            if (openCashRegister is not null)
                SelectRow(openCashRegister.ID_Caja);
        }
        catch (Exception ex) { ShowError(ex); }
    }
    private void OpenCashRegister(object? sender, EventArgs e)
    {
        if (currentUserId <= 0 || !currentUserLoaded)
        {
            MessageBox.Show("No se pudo identificar al usuario de la sesión. Cierre sesión e ingrese nuevamente.", "Caja", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!TryAmount(txtMontoInicial.Text, out var amount)) return;
        try { using var db = CreateContext(); var openedId = new CashRegisterRepository(db).Open(currentUserId, amount); MessageBox.Show("Caja abierta correctamente.", "Caja", MessageBoxButtons.OK, MessageBoxIcon.Information); LoadCashRegisters(); SelectRow(openedId); }
        catch (Exception ex) { ShowError(ex); }
    }
    private void SelectRow(int id)
    {
        var rowIndex = dgvProductos.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => r.DataBoundItem is CashRow row && row.ID_Caja == id)?.Index ?? -1;
        if (rowIndex >= 0)
        {
            dgvProductos.CurrentCell = dgvProductos.Rows[rowIndex].Cells[0];
            SelectCashRegister(dgvProductos, new DataGridViewCellEventArgs(0, rowIndex));
        }
    }

    private void SelectCashRegister(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || dgvProductos.Rows[e.RowIndex].DataBoundItem is not CashRow row) return;
        cashRegisterId = row.ID_Caja;
        cmbUsuario.SelectedValue = row.ID_Usuario;
        userValueLabel.Text = row.Usuario;
        cmbUsuario.Enabled = false;
        cmbEstado.SelectedItem = row.Estado.ToUpperInvariant();
        stateValueLabel.Text = row.Estado.ToUpperInvariant();
        dtpFechaApertura.Value = row.Fecha_Apertura;
        dtpFechaCierre.Value = row.Fecha_Cierre ?? DateTime.Now;
        txtMontoInicial.Text = row.Monto_Inicial.ToString("0.00");
        txtMontoFinal.Text = row.Monto_Final?.ToString("0.00") ?? string.Empty;
        txtMontoInicial.Enabled = false;
        var canClose = !row.Fecha_Cierre.HasValue && row.ID_Usuario == currentUserId;
        txtMontoFinal.Enabled = canClose;
        btnGuardar.Enabled = canClose;
        btnNuevo.Enabled = !HasOpenCashRegisterForCurrentUser();
        newCashButton.Enabled = !HasOpenCashRegisterForCurrentUser();
        using var context = CreateContext();
        var expectedAmount = new CashRegisterRepository(context).GetExpectedCashAmount(row.ID_Caja);
        expectedCashLabel.Text = $"Monto esperado: {expectedAmount:C2}";
    }
    private void StartNewCashRegister(object? sender, EventArgs e)
    {
        if (HasOpenCashRegisterForCurrentUser())
        {
            MessageBox.Show("Debe cerrar la caja abierta antes de preparar una nueva apertura.", "Caja", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        PrepareOpening();
    }

    private bool HasOpenCashRegisterForCurrentUser()
    {
        using var context = CreateContext();
        return new CashRegisterRepository(context).GetOpenByUser(currentUserId) is not null;
    }
    private void CloseCashRegister(object? sender, EventArgs e)
    {
        if (!cashRegisterId.HasValue) { MessageBox.Show("Seleccione una caja abierta para cerrarla.", "Caja", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        var selectedRow = dgvProductos.CurrentRow?.DataBoundItem as CashRow;
        if (selectedRow is not null && selectedRow.ID_Usuario != currentUserId)
        {
            MessageBox.Show("Inicie sesión con el usuario de la caja correspondiente para poder cerrarla.", "Caja", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!TryAmount(txtMontoFinal.Text, out var amount))
        {
            MessageBox.Show("Ingrese un monto final válido para cerrar la caja.", "Caja", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            using var db = CreateContext();
            var repository = new CashRegisterRepository(db);
            var expectedAmount = decimal.Round(repository.GetExpectedCashAmount(cashRegisterId.Value), 2);
            var enteredAmount = decimal.Round(amount, 2);

            if (enteredAmount != expectedAmount)
            {
                var difference = enteredAmount - expectedAmount;
                var differenceLabel = difference > 0 ? $"Sobrante: {difference:C2}" : $"Faltante: {Math.Abs(difference):C2}";
                var confirmation = MessageBox.Show(
                    $"El monto ingresado para cerrar la caja no coincide con el monto esperado por el sistema.\n\n" +
                    $"Monto esperado: {expectedAmount:C2}\n" +
                    $"Monto ingresado: {enteredAmount:C2}\n" +
                    $"{differenceLabel}\n\n" +
                    "¿Desea cerrar la caja de todas formas?",
                    "Diferencia en el cierre de caja",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmation != DialogResult.Yes)
                    return;
            }

            repository.Close(cashRegisterId.Value, enteredAmount);
            MessageBox.Show("Caja cerrada correctamente.", "Caja", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadCashRegisters();
            PrepareOpening();
        }
        catch (Exception ex) { ShowError(ex); }
    }
    private void PrepareOpening()
    {
        cashRegisterId = null;
        cmbUsuario.Enabled = false;
        cmbEstado.SelectedItem = "CERRADA";
        stateValueLabel.Text = "CERRADA";
        txtMontoInicial.Clear();
        txtMontoInicial.Enabled = true;
        txtMontoFinal.Clear();
        txtMontoFinal.Enabled = false;
        expectedCashLabel.Text = string.Empty;
        dtpFechaApertura.Value = DateTime.Now;
        dtpFechaCierre.Value = DateTime.Now;
        btnGuardar.Enabled = false;
        btnNuevo.Enabled = true;
        newCashButton.Enabled = true;
        dgvProductos.ClearSelection();
        userValueLabel.Text = currentUserName;
    }
    private static bool TryAmount(string value, out decimal amount) => decimal.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out amount) || decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out amount);
    private sealed record CashRow(int ID_Caja, string Usuario, DateTime Fecha_Apertura, DateTime? Fecha_Cierre, decimal Monto_Inicial, decimal? Monto_Final, string Estado, int ID_Usuario);
    private static void ShowError(Exception ex) => MessageBox.Show(ex.GetBaseException().Message, "Caja", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private void CashRegisterForms_Load(object sender, EventArgs e)
    {

    }

    private void cmbUsuario_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}





