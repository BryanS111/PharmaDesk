using FarmaDesk.BusinessLogic;
using FarmaDesk.DataAccess;
using FarmaDesk.Entity;
using System.Globalization;

namespace FarmaDesk.Desktop.Forms;

public partial class CompraForm : Form
{
    private readonly int currentUserId;
    private readonly List<DetalleCompra> lines = new();
    public CompraForm(int currentUserId)
    {
        this.currentUserId = currentUserId;
        InitializeComponent();
        cmbProveedor.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbProducto.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPresentacion.DropDownStyle = ComboBoxStyle.DropDownList;
        ConfigureGrids();
        Load += (_, _) => { LoadLookups(); CargarCompras(); ClearForm(); };
        cmbProducto.SelectedIndexChanged += (_, _) => LoadPresentations();
        btnAgregar.Click += AddLine; btnQuitar.Click += RemoveLine; btnGuardar.Click += GuardarCompra; btnLimpiar.Click += (_, _) => ClearForm();
    }
    private static AppDBContext CreateContext() => new AppDBContextFactory().CreateDbContext([]);
    private void ConfigureGrids()
    {
        dgvDetalle.AutoGenerateColumns = false; dgvDetalle.AllowUserToAddRows = false; dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dProducto.DataPropertyName = nameof(DetalleCompra.ProductName); dPresentacion.DataPropertyName = nameof(DetalleCompra.PresentationName); dUnidades.DataPropertyName = nameof(DetalleCompra.UnitsPerPresentation); dCantidad.DataPropertyName = nameof(DetalleCompra.Quantity); dPrecio.DataPropertyName = nameof(DetalleCompra.Price); dSubtotal.DataPropertyName = nameof(DetalleCompra.Subtotal); dPrecio.DefaultCellStyle.Format = "C2"; dSubtotal.DefaultCellStyle.Format = "C2";
        dgvDetalle.CellContentClick += (_, args) =>
        {
            if (args.RowIndex < 0 || args.ColumnIndex < 0 ||
                dgvDetalle.Columns[args.ColumnIndex].Name != "dEliminar")
                return;

            if (dgvDetalle.Rows[args.RowIndex].DataBoundItem is DetalleCompra line)
            {
                lines.Remove(line);
                RefreshDetails();
            }
        };
        dgvCompras.AutoGenerateColumns = false; dgvCompras.AllowUserToAddRows = false; dgvCompras.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        hId.DataPropertyName = nameof(CompraResumen.ID_Compra); hProveedor.DataPropertyName = nameof(CompraResumen.Proveedor); hFecha.DataPropertyName = nameof(CompraResumen.Fecha); hTotal.DataPropertyName = nameof(CompraResumen.Total); hNotas.DataPropertyName = nameof(CompraResumen.Observaciones); hFecha.DefaultCellStyle.Format = "g"; hTotal.DefaultCellStyle.Format = "C2";
    }
    private void LoadLookups()
    {
        try { using var db = CreateContext(); var r = new CompraRepository(db); cmbProveedor.DataSource = r.GetSuppliers(); cmbProveedor.DisplayMember = nameof(Supplier.Proveedor); cmbProveedor.ValueMember = nameof(Supplier.ID_Proveedor); cmbProducto.DataSource = r.GetProducts(); cmbProducto.DisplayMember = nameof(ProductoEntity.Producto); cmbProducto.ValueMember = nameof(ProductoEntity.ID_Producto); }
        catch (Exception ex) { ShowError(ex); }
    }
    private void LoadPresentations()
    {
        if (cmbProducto.SelectedValue is not int productId) { cmbPresentacion.DataSource = null; return; }
        try { using var db = CreateContext(); cmbPresentacion.DataSource = new CompraRepository(db).GetPresentations(productId); cmbPresentacion.DisplayMember = nameof(PresentacionesEntity.Presentacion); cmbPresentacion.ValueMember = nameof(PresentacionesEntity.ID_Presentacion); }
        catch (Exception ex) { ShowError(ex); }
    }
    private void AddLine(object? sender, EventArgs e)
    {
        if (cmbProducto.SelectedItem is not ProductoEntity product || cmbPresentacion.SelectedItem is not PresentacionesEntity presentation) { MessageBox.Show("Seleccione producto y presentación.", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (!int.TryParse(txtCantidad.Text, out var quantity) || quantity <= 0 || !decimal.TryParse(txtPrecio.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var price) || price < 0) { MessageBox.Show("Cantidad y precio de compra deben ser valores válidos.", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        lines.Add(new DetalleCompra(product.ID_Producto, presentation.ID_Presentacion, product.Producto, presentation.Presentacion, presentation.Unidades_Equivalentes, quantity, price)); RefreshDetails();
    }
    private void RemoveLine(object? sender, EventArgs e) { if (dgvDetalle.CurrentRow?.DataBoundItem is DetalleCompra line) { lines.Remove(line); RefreshDetails(); } }
    private void RefreshDetails() { dgvDetalle.DataSource = null; dgvDetalle.DataSource = lines.ToList(); lblTotal.Text = lines.Sum(l => l.Subtotal).ToString("C2"); }
    private void GuardarCompra(object? sender, EventArgs e)
    {
        try { using var db = CreateContext(); new CompraRepository(db).Save((int)cmbProveedor.SelectedValue!, currentUserId, dtpFecha.Value, txtObservaciones.Text, lines); MessageBox.Show("Compra guardada y existencias actualizadas.", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Information); CargarCompras(); ClearForm(); }
        catch (Exception ex) { ShowError(ex); }
    }
    private void CargarCompras() { try { using var db = CreateContext(); dgvCompras.DataSource = new CompraRepository(db).GetAll(); } catch (Exception ex) { ShowError(ex); } }
    private void ClearForm() { lines.Clear(); RefreshDetails(); dtpFecha.Value = DateTime.Now; txtCantidad.Clear(); txtPrecio.Clear(); txtObservaciones.Clear(); dgvDetalle.ClearSelection(); }
    private static void ShowError(Exception ex) => MessageBox.Show(ex.GetBaseException().Message, "Compras", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
