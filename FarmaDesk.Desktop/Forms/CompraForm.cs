using FarmaDesk.BusinessLogic;
using FarmaDesk.DataAccess;
using FarmaDesk.Entity;
using System.Globalization;

namespace FarmaDesk.Desktop.Forms;

public partial class CompraForm : Form
{
    private readonly int currentUserId;
    private readonly List<DetalleCompra> lines = new();
    private List<ProductoCompraConsulta> productCatalog = new();
    private bool viewingPurchase;
    private int? viewedPurchaseId;

    public CompraForm(int currentUserId)
    {
        this.currentUserId = currentUserId;
        InitializeComponent();
        ConfigureGrids();
        Load += (_, _) => { LoadLookups(); CargarCompras(); CargarCatalogoProductos(); LimpiarFormulario(); };
        cmbProducto.SelectedIndexChanged += (_, _) => LoadPresentations();
        txtBuscarProducto.TextChanged += (_, _) => FiltrarCatalogo(txtBuscarProducto.Text);
        dgvProductosConsulta.CellDoubleClick += SeleccionarProductoDesdeCatalogo;
        dgvProductosConsulta.CellFormatting += ResaltarStockBajo;
        dgvCompras.CellClick += HistorialCellClick;
        btnAgregar.Click += AddLine;
        btnQuitar.Click += RemoveLine;
        btnGuardar.Click += GuardarCompra;
        btnLimpiar.Click += (_, _) => LimpiarFormulario();
    }

    private static AppDBContext CreateContext() => new AppDBContextFactory().CreateDbContext([]);

    private void ConfigureGrids()
    {
        dgvDetalle.AllowUserToAddRows = false;
        dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dProducto.DataPropertyName = nameof(DetalleCompra.ProductName);
        dPresentacion.DataPropertyName = nameof(DetalleCompra.PresentationName);
        dUnidades.DataPropertyName = nameof(DetalleCompra.UnitsPerPresentation);
        dCantidad.DataPropertyName = nameof(DetalleCompra.Quantity);
        dPrecio.DataPropertyName = nameof(DetalleCompra.Price);
        dSubtotal.DataPropertyName = nameof(DetalleCompra.Subtotal);
        dPrecio.DefaultCellStyle.Format = "C2";
        dSubtotal.DefaultCellStyle.Format = "C2";

        dgvCompras.AllowUserToAddRows = false;
        dgvCompras.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        hId.DataPropertyName = nameof(CompraResumen.ID_Compra);
        hProveedor.DataPropertyName = nameof(CompraResumen.Proveedor);
        hFecha.DataPropertyName = nameof(CompraResumen.Fecha);
        hTotal.DataPropertyName = nameof(CompraResumen.Total);
        hNotas.DataPropertyName = nameof(CompraResumen.Observaciones);
        hFecha.DefaultCellStyle.Format = "g";
        hTotal.DefaultCellStyle.Format = "C2";

        dgvDetalle.AutoGenerateColumns = false;
        dgvCompras.AutoGenerateColumns = false;
        dgvProductosConsulta.AutoGenerateColumns = false;
    }

    private void LoadLookups()
    {
        try
        {
            using var db = CreateContext();
            var repository = new CompraRepository(db);
            cmbProveedor.DataSource = repository.GetSuppliers();
            cmbProveedor.DisplayMember = nameof(Supplier.Proveedor);
            cmbProveedor.ValueMember = nameof(Supplier.ID_Proveedor);
            cmbProducto.DataSource = repository.GetProducts();
            cmbProducto.DisplayMember = nameof(ProductoEntity.Producto);
            cmbProducto.ValueMember = nameof(ProductoEntity.ID_Producto);
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void LoadPresentations()
    {
        if (cmbProducto.SelectedValue is not int productId)
        {
            cmbPresentacion.DataSource = null;
            return;
        }
        try
        {
            using var db = CreateContext();
            cmbPresentacion.DataSource = new CompraRepository(db).GetPresentations(productId);
            cmbPresentacion.DisplayMember = nameof(PresentacionesEntity.Presentacion);
            cmbPresentacion.ValueMember = nameof(PresentacionesEntity.ID_Presentacion);
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void AddLine(object? sender, EventArgs e)
    {
        if (cmbProveedor.SelectedItem is not Supplier)
        {
            MessageBox.Show("Seleccione un proveedor.", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (cmbProducto.SelectedItem is not ProductoEntity product || cmbPresentacion.SelectedItem is not PresentacionesEntity presentation)
        {
            MessageBox.Show("Seleccione producto y presentación.", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!int.TryParse(txtCantidad.Text, out var quantity) || quantity <= 0 ||
            !decimal.TryParse(txtPrecio.Text, NumberStyles.AllowDecimalPoint, CultureInfo.CurrentCulture, out var price) || price <= 0)
        {
            MessageBox.Show("Cantidad debe ser entera mayor que cero y el precio debe ser mayor que cero.", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var existingIndex = lines.FindIndex(line => line.ProductId == product.ID_Producto && line.PresentationId == presentation.ID_Presentacion);
        if (existingIndex >= 0)
        {
            var existing = lines[existingIndex];
            lines[existingIndex] = existing with { Quantity = existing.Quantity + quantity };
        }
        else
        {
            lines.Add(new DetalleCompra(product.ID_Producto, presentation.ID_Presentacion, product.Producto,
                presentation.Presentacion, presentation.Unidades_Equivalentes, quantity, price));
        }
        RefreshDetails();
    }

    private void RemoveLine(object? sender, EventArgs e)
    {
        if (viewingPurchase) return;
        if (dgvDetalle.CurrentRow?.DataBoundItem is DetalleCompra line)
        {
            lines.Remove(line);
            RefreshDetails();
        }
    }

    private void RefreshDetails()
    {
        dgvDetalle.DataSource = null;
        dgvDetalle.DataSource = lines.ToList();
        lblTotal.Text = "Total: " + lines.Sum(l => l.Subtotal).ToString("C2");
    }

    private void GuardarCompra(object? sender, EventArgs e)
    {
        if (viewingPurchase) return;
        if (lines.Count == 0)
        {
            MessageBox.Show("Agregue al menos un detalle de compra.", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            if (cmbProveedor.SelectedValue is not int supplierId)
            {
                MessageBox.Show("Seleccione un proveedor.", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dtpFecha.Value > DateTime.Now)
            {
                MessageBox.Show("La fecha de la compra no puede ser futura.", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using var db = CreateContext();
            new CompraRepository(db).Save(supplierId, currentUserId, dtpFecha.Value, txtObservaciones.Text, lines);
            MessageBox.Show("Compra guardada y existencias actualizadas.", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Information);
            CargarCompras();
            CargarCatalogoProductos();
            LimpiarFormulario();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void HistorialCellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        if (dgvCompras.Rows[e.RowIndex].Cells[hId.Index].Value is not object idValue || !int.TryParse(idValue.ToString(), out var purchaseId)) return;

        if (dgvCompras.Columns[e.ColumnIndex].Name == "cancelar")
        {
            CancelarCompra(purchaseId);
            return;
        }
        CargarCompraEnModoLectura(purchaseId);
    }

    private void CancelarCompra(int purchaseId)
    {
        var answer = MessageBox.Show("La compra y sus detalles se cancelarán, y el stock será revertido. ¿Desea continuar?", "Cancelar compra", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;
        try
        {
            using var db = CreateContext();
            new CompraRepository(db).Cancel(purchaseId);
            CargarCompras();
            CargarCatalogoProductos();
            LimpiarFormulario();
            MessageBox.Show("Compra cancelada correctamente y stock revertido.", "Compras", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void CargarCompraEnModoLectura(int purchaseId)
    {
        try
        {
            using var db = CreateContext();
            var repository = new CompraRepository(db);
            var header = repository.GetHeader(purchaseId);
            var details = repository.GetDetails(purchaseId);
            if (header is null) return;

            lines.Clear();
            lines.AddRange(details.Select(d => new DetalleCompra(d.ProductId, d.PresentationId, d.ProductName,
                d.PresentationName, d.UnitsPerPresentation, d.Quantity, d.Price)));
            viewedPurchaseId = header.ID_Compra;
            cmbProveedor.SelectedValue = header.ID_Proveedor;
            dtpFecha.Value = header.Fecha;
            txtObservaciones.Text = header.Observaciones ?? string.Empty;
            RefreshDetails();
            SetViewMode(true);
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void CargarCompras()
    {
        try { using var db = CreateContext(); dgvCompras.DataSource = new CompraRepository(db).GetAll(); }
        catch (Exception ex) { ShowError(ex); }
    }

    private void CargarCatalogoProductos()
    {
        try
        {
            using var db = CreateContext();
            productCatalog = new CompraRepository(db).GetProductCatalog();
            FiltrarCatalogo(txtBuscarProducto.Text);
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void FiltrarCatalogo(string? search)
    {
        var term = search?.Trim() ?? string.Empty;
        var filtered = string.IsNullOrEmpty(term)
            ? productCatalog
            : productCatalog.Where(p => p.Producto.Contains(term, StringComparison.CurrentCultureIgnoreCase) ||
                p.Categoria.Contains(term, StringComparison.CurrentCultureIgnoreCase) ||
                p.Presentacion.Contains(term, StringComparison.CurrentCultureIgnoreCase)).ToList();
        dgvProductosConsulta.DataSource = filtered;
    }

    private void ResaltarStockBajo(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvProductosConsulta.Rows.Count) return;
        if (dgvProductosConsulta.Rows[e.RowIndex].DataBoundItem is ProductoCompraConsulta product && product.StockActual <= product.StockMinimo)
        {
            e.CellStyle.BackColor = Color.FromArgb(254, 226, 226);
            e.CellStyle.ForeColor = Color.FromArgb(127, 29, 29);
        }
    }

    private void SeleccionarProductoDesdeCatalogo(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || viewingPurchase) return;
        if (dgvProductosConsulta.Rows[e.RowIndex].DataBoundItem is not ProductoCompraConsulta product) return;
        cmbProducto.SelectedValue = product.ID_Producto;
        if (product.ID_Presentacion.HasValue)
            cmbPresentacion.SelectedValue = product.ID_Presentacion.Value;
    }

    private void SetViewMode(bool readOnly)
    {
        viewingPurchase = readOnly;
        if (readOnly && viewedPurchaseId.HasValue)
        {
            lblModoCompra.Text = $"Viendo compra #{viewedPurchaseId.Value} - presione Limpiar para registrar una nueva";
            lblModoCompra.Visible = true;
        }
        cmbProveedor.Enabled = !readOnly;
        cmbProducto.Enabled = !readOnly;
        cmbPresentacion.Enabled = !readOnly;
        dtpFecha.Enabled = !readOnly;
        txtCantidad.Enabled = !readOnly;
        txtPrecio.Enabled = !readOnly;
        txtObservaciones.Enabled = !readOnly;
        btnAgregar.Enabled = !readOnly;
        btnQuitar.Enabled = !readOnly;
        btnGuardar.Enabled = !readOnly;
        dgvDetalle.ReadOnly = true;
    }

    private void LimpiarFormulario()
    {
        viewedPurchaseId = null;
        SetViewMode(false);
        lblModoCompra.Text = string.Empty;
        lblModoCompra.Visible = false;
        lines.Clear();
        RefreshDetails();
        dtpFecha.Value = DateTime.Now;
        txtCantidad.Clear();
        txtPrecio.Clear();
        txtObservaciones.Clear();
        dgvDetalle.ClearSelection();
    }

    private static void ShowError(Exception ex) => MessageBox.Show(ex.GetBaseException().Message, "Compras", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private void dgvProductosConsulta_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {

    }
}
