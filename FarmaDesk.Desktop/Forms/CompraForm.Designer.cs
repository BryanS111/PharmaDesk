using FarmaDesk.Desktop.UI;

namespace FarmaDesk.Desktop.Forms;

partial class CompraForm
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CompraForm));
        DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
        cmbProveedor = new ModernComboBox();
        cmbProducto = new ModernComboBox();
        cmbPresentacion = new ModernComboBox();
        dtpFecha = new DateTimePicker();
        txtCantidad = new ModernTextBox();
        txtPrecio = new ModernTextBox();
        txtObservaciones = new ModernTextBox();
        btnAgregar = new ModernButton();
        btnQuitar = new ModernButton();
        btnGuardar = new ModernButton();
        btnLimpiar = new ModernButton();
        dgvDetalle = new ModernDataGridView();
        dProducto = new DataGridViewTextBoxColumn();
        dPresentacion = new DataGridViewTextBoxColumn();
        dUnidades = new DataGridViewTextBoxColumn();
        dCantidad = new DataGridViewTextBoxColumn();
        dPrecio = new DataGridViewTextBoxColumn();
        dSubtotal = new DataGridViewTextBoxColumn();
        dEliminar = new DataGridViewImageColumn();
        dgvCompras = new ModernDataGridView();
        hId = new DataGridViewTextBoxColumn();
        hProveedor = new DataGridViewTextBoxColumn();
        hFecha = new DataGridViewTextBoxColumn();
        hTotal = new DataGridViewTextBoxColumn();
        hNotas = new DataGridViewTextBoxColumn();
        hCancelar = new DataGridViewImageColumn();
        panelProductos = new Panel();
        dgvProductosConsulta = new ModernDataGridView();
        txtBuscarProducto = new ModernTextBox();
        lblBuscarProducto = new Label();
        lblTotal = new Label();
        lblModoCompra = new Label();
        lblTitulo = new Label();
        lblProveedor = new Label();
        lblFecha = new Label();
        lblProducto = new Label();
        lblPresentacion = new Label();
        lblCantidad = new Label();
        lblPrecio = new Label();
        lblObservaciones = new Label();
        pIdProducto = new DataGridViewTextBoxColumn();
        pProducto = new DataGridViewTextBoxColumn();
        pCategoria = new DataGridViewTextBoxColumn();
        pPresentacion = new DataGridViewTextBoxColumn();
        pStock = new DataGridViewTextBoxColumn();
        pMinimo = new DataGridViewTextBoxColumn();
        pUltimoPrecio = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvCompras).BeginInit();
        panelProductos.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvProductosConsulta).BeginInit();
        SuspendLayout();
        //
        // cmbProveedor
        //
        cmbProveedor.BackColor = Color.White;
        cmbProveedor.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbProveedor.FlatStyle = FlatStyle.Flat;
        cmbProveedor.Font = new Font("Segoe UI", 9.5F);
        cmbProveedor.ForeColor = Color.FromArgb(30, 41, 59);
        cmbProveedor.Location = new Point(30, 80);
        cmbProveedor.Name = "cmbProveedor";
        cmbProveedor.Size = new Size(260, 25);
        cmbProveedor.TabIndex = 9;
        // 
        // cmbProducto
        // 
        cmbProducto.BackColor = Color.White;
        cmbProducto.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbProducto.FlatStyle = FlatStyle.Flat;
        cmbProducto.Font = new Font("Segoe UI", 9.5F);
        cmbProducto.ForeColor = Color.FromArgb(30, 41, 59);
        cmbProducto.Location = new Point(30, 140);
        cmbProducto.Name = "cmbProducto";
        cmbProducto.Size = new Size(260, 25);
        cmbProducto.TabIndex = 10;
        // 
        // cmbPresentacion
        // 
        cmbPresentacion.BackColor = Color.White;
        cmbPresentacion.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPresentacion.FlatStyle = FlatStyle.Flat;
        cmbPresentacion.Font = new Font("Segoe UI", 9.5F);
        cmbPresentacion.ForeColor = Color.FromArgb(30, 41, 59);
        cmbPresentacion.Location = new Point(320, 140);
        cmbPresentacion.Name = "cmbPresentacion";
        cmbPresentacion.Size = new Size(220, 25);
        cmbPresentacion.TabIndex = 11;
        // 
        // dtpFecha
        // 
        dtpFecha.Font = new Font("Segoe UI", 9.5F);
        dtpFecha.Location = new Point(320, 80);
        dtpFecha.Name = "dtpFecha";
        dtpFecha.Size = new Size(220, 24);
        dtpFecha.TabIndex = 12;
        // 
        // txtCantidad
        // 
        txtCantidad.BackColor = Color.White;
        txtCantidad.BorderRadius = 7;
        txtCantidad.Location = new Point(546, 138);
        txtCantidad.Multiline = false;
        txtCantidad.Name = "txtCantidad";
        txtCantidad.Padding = new Padding(10, 6, 10, 6);
        txtCantidad.PasswordChar = '\0';
        txtCantidad.Placeholder = "";
        txtCantidad.Size = new Size(90, 25);
        txtCantidad.TabIndex = 13;
        txtCantidad.UseSystemPasswordChar = false;
        // 
        // txtPrecio
        // 
        txtPrecio.BackColor = Color.White;
        txtPrecio.BorderRadius = 7;
        txtPrecio.Location = new Point(650, 138);
        txtPrecio.Multiline = false;
        txtPrecio.Name = "txtPrecio";
        txtPrecio.Padding = new Padding(10, 6, 10, 6);
        txtPrecio.PasswordChar = '\0';
        txtPrecio.Placeholder = "";
        txtPrecio.Size = new Size(110, 25);
        txtPrecio.TabIndex = 14;
        txtPrecio.UseSystemPasswordChar = false;
        // 
        // txtObservaciones
        // 
        txtObservaciones.BackColor = Color.White;
        txtObservaciones.BorderRadius = 7;
        txtObservaciones.Location = new Point(30, 395);
        txtObservaciones.Multiline = true;
        txtObservaciones.Name = "txtObservaciones";
        txtObservaciones.Padding = new Padding(10, 6, 10, 6);
        txtObservaciones.PasswordChar = '\0';
        txtObservaciones.Placeholder = "";
        txtObservaciones.Size = new Size(400, 50);
        txtObservaciones.TabIndex = 16;
        txtObservaciones.UseSystemPasswordChar = false;
        // 
        // btnAgregar
        // 
        btnAgregar.BackColor = Color.FromArgb(20, 184, 166);
        btnAgregar.BorderRadius = 8;
        btnAgregar.FlatStyle = FlatStyle.Flat;
        btnAgregar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAgregar.ForeColor = Color.White;
        btnAgregar.Location = new Point(570, 175);
        btnAgregar.Name = "btnAgregar";
        btnAgregar.Size = new Size(100, 28);
        btnAgregar.TabIndex = 17;
        btnAgregar.Text = "Agregar";
        btnAgregar.UseVisualStyleBackColor = false;
        btnAgregar.Variant = ButtonVariant.Primary;
        // 
        // btnQuitar
        // 
        btnQuitar.BackColor = Color.FromArgb(239, 68, 68);
        btnQuitar.BorderRadius = 8;
        btnQuitar.FlatStyle = FlatStyle.Flat;
        btnQuitar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnQuitar.ForeColor = Color.White;
        btnQuitar.Location = new Point(680, 175);
        btnQuitar.Name = "btnQuitar";
        btnQuitar.Size = new Size(100, 28);
        btnQuitar.TabIndex = 18;
        btnQuitar.Text = "Quitar";
        btnQuitar.UseVisualStyleBackColor = false;
        btnQuitar.Variant = ButtonVariant.Danger;
        // 
        // btnGuardar
        // 
        btnGuardar.BackColor = Color.FromArgb(16, 185, 129);
        btnGuardar.BorderRadius = 8;
        btnGuardar.FlatStyle = FlatStyle.Flat;
        btnGuardar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnGuardar.ForeColor = Color.White;
        btnGuardar.Location = new Point(570, 455);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(105, 30);
        btnGuardar.TabIndex = 19;
        btnGuardar.Text = "Guardar compra";
        btnGuardar.UseVisualStyleBackColor = false;
        btnGuardar.Variant = ButtonVariant.Success;
        // 
        // btnLimpiar
        // 
        btnLimpiar.BackColor = Color.FromArgb(226, 232, 240);
        btnLimpiar.BorderRadius = 8;
        btnLimpiar.FlatStyle = FlatStyle.Flat;
        btnLimpiar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLimpiar.ForeColor = Color.FromArgb(30, 41, 59);
        btnLimpiar.Location = new Point(690, 455);
        btnLimpiar.Name = "btnLimpiar";
        btnLimpiar.Size = new Size(100, 30);
        btnLimpiar.TabIndex = 20;
        btnLimpiar.Text = "Limpiar";
        btnLimpiar.UseVisualStyleBackColor = false;
        btnLimpiar.Variant = ButtonVariant.Secondary;
        // 
        // dgvDetalle
        // 
        dgvDetalle.AllowUserToAddRows = false;
        dgvDetalle.AllowUserToDeleteRows = false;
        dgvDetalle.AllowUserToResizeRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 253, 250);
        dataGridViewCellStyle1.ForeColor = Color.FromArgb(40, 40, 40);
        dgvDetalle.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDetalle.BackgroundColor = Color.White;
        dgvDetalle.BorderStyle = BorderStyle.None;
        dgvDetalle.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvDetalle.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(15, 118, 110);
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.White;
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(15, 118, 110);
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        dgvDetalle.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        dgvDetalle.ColumnHeadersHeight = 44;
        dgvDetalle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvDetalle.Columns.AddRange(new DataGridViewColumn[] { dProducto, dPresentacion, dUnidades, dCantidad, dPrecio, dSubtotal, dEliminar });
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(40, 40, 40);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(204, 251, 241);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(19, 78, 74);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        dgvDetalle.DefaultCellStyle = dataGridViewCellStyle3;
        dgvDetalle.EnableHeadersVisualStyles = false;
        dgvDetalle.GridColor = Color.FromArgb(226, 232, 240);
        dgvDetalle.Location = new Point(30, 215);
        dgvDetalle.MultiSelect = false;
        dgvDetalle.Name = "dgvDetalle";
        dgvDetalle.RowHeadersVisible = false;
        dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDetalle.Size = new Size(880, 145);
        dgvDetalle.TabIndex = 21;
        dgvDetalle.Theme = GridTheme.TealClean;
        // 
        // dProducto
        // 
        dProducto.HeaderText = "Producto";
        dProducto.Name = "dProducto";
        dProducto.ReadOnly = true;
        // 
        // dPresentacion
        // 
        dPresentacion.HeaderText = "Presentacion";
        dPresentacion.Name = "dPresentacion";
        dPresentacion.ReadOnly = true;
        // 
        // dUnidades
        // 
        dUnidades.HeaderText = "Unidades equivalentes";
        dUnidades.Name = "dUnidades";
        dUnidades.ReadOnly = true;
        // 
        // dCantidad
        // 
        dCantidad.HeaderText = "Cantidad";
        dCantidad.Name = "dCantidad";
        dCantidad.ReadOnly = true;
        // 
        // dPrecio
        // 
        dPrecio.HeaderText = "Precio";
        dPrecio.Name = "dPrecio";
        dPrecio.ReadOnly = true;
        // 
        // dSubtotal
        // 
        dSubtotal.HeaderText = "Subtotal";
        dSubtotal.Name = "dSubtotal";
        dSubtotal.ReadOnly = true;
        //
        // dEliminar
        //
        dEliminar.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        dEliminar.HeaderText = "";
        dEliminar.Image = Properties.Resources.eliminar;
        dEliminar.ImageLayout = DataGridViewImageCellLayout.Zoom;
        dEliminar.MinimumWidth = 35;
        dEliminar.Name = "dEliminar";
        dEliminar.ReadOnly = true;
        dEliminar.Resizable = DataGridViewTriState.False;
        dEliminar.Width = 42;
        //
        // dgvCompras
        //
        dgvCompras.AllowUserToAddRows = false;
        dgvCompras.AllowUserToDeleteRows = false;
        dgvCompras.AllowUserToResizeRows = false;
        dataGridViewCellStyle4.BackColor = Color.FromArgb(240, 253, 250);
        dataGridViewCellStyle4.ForeColor = Color.FromArgb(40, 40, 40);
        dgvCompras.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
        dgvCompras.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCompras.BackgroundColor = Color.White;
        dgvCompras.BorderStyle = BorderStyle.None;
        dgvCompras.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvCompras.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle5.BackColor = Color.FromArgb(15, 118, 110);
        dataGridViewCellStyle5.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle5.ForeColor = Color.White;
        dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(15, 118, 110);
        dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
        dgvCompras.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
        dgvCompras.ColumnHeadersHeight = 34;
        dgvCompras.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvCompras.Columns.AddRange(new DataGridViewColumn[] { hId, hProveedor, hFecha, hTotal, hNotas, hCancelar });
        dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle7.BackColor = Color.White;
        dataGridViewCellStyle7.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle7.ForeColor = Color.FromArgb(40, 40, 40);
        dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(204, 251, 241);
        dataGridViewCellStyle7.SelectionForeColor = Color.FromArgb(19, 78, 74);
        dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
        dgvCompras.DefaultCellStyle = dataGridViewCellStyle7;
        dgvCompras.EnableHeadersVisualStyles = false;
        dgvCompras.GridColor = Color.FromArgb(226, 232, 240);
        dgvCompras.Location = new Point(30, 510);
        dgvCompras.MultiSelect = false;
        dgvCompras.Name = "dgvCompras";
        dgvCompras.RowHeadersVisible = false;
        dgvCompras.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCompras.Size = new Size(880, 160);
        dgvCompras.TabIndex = 22;
        dgvCompras.Theme = GridTheme.TealClean;
        // 
        // hId
        // 
        hId.HeaderText = "ID";
        hId.Name = "hId";
        hId.ReadOnly = true;
        // 
        // hProveedor
        // 
        hProveedor.HeaderText = "Proveedor";
        hProveedor.Name = "hProveedor";
        hProveedor.ReadOnly = true;
        // 
        // hFecha
        // 
        hFecha.HeaderText = "Fecha";
        hFecha.Name = "hFecha";
        hFecha.ReadOnly = true;
        // 
        // hTotal
        // 
        hTotal.HeaderText = "Total";
        hTotal.Name = "hTotal";
        hTotal.ReadOnly = true;
        // 
        // hNotas
        // 
        hNotas.HeaderText = "Observaciones";
        hNotas.Name = "hNotas";
        hNotas.ReadOnly = true;
        // 
        // hCancelar
        // 
        hCancelar.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
        dataGridViewCellStyle6.NullValue = resources.GetObject("dataGridViewCellStyle6.NullValue");
        dataGridViewCellStyle6.Padding = new Padding(4);
        hCancelar.DefaultCellStyle = dataGridViewCellStyle6;
        hCancelar.HeaderText = "";
        hCancelar.Image = Properties.Resources.eliminar;
        hCancelar.ImageLayout = DataGridViewImageCellLayout.Zoom;
        hCancelar.MinimumWidth = 35;
        hCancelar.Name = "hCancelar";
        hCancelar.ReadOnly = true;
        hCancelar.Resizable = DataGridViewTriState.False;
        hCancelar.Width = 40;
        // 
        // panelProductos
        // 
        panelProductos.BackColor = Color.White;
        panelProductos.BorderStyle = BorderStyle.FixedSingle;
        panelProductos.Controls.Add(dgvProductosConsulta);
        panelProductos.Controls.Add(txtBuscarProducto);
        panelProductos.Controls.Add(lblBuscarProducto);
        panelProductos.Location = new Point(941, 20);
        panelProductos.Name = "panelProductos";
        panelProductos.Size = new Size(817, 650);
        panelProductos.TabIndex = 0;
        // 
        // dgvProductosConsulta
        // 
        dgvProductosConsulta.AllowUserToAddRows = false;
        dgvProductosConsulta.AllowUserToDeleteRows = false;
        dgvProductosConsulta.AllowUserToResizeRows = false;
        dataGridViewCellStyle8.BackColor = Color.FromArgb(240, 253, 250);
        dataGridViewCellStyle8.ForeColor = Color.FromArgb(40, 40, 40);
        dgvProductosConsulta.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle8;
        dgvProductosConsulta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvProductosConsulta.BackgroundColor = Color.White;
        dgvProductosConsulta.BorderStyle = BorderStyle.None;
        dgvProductosConsulta.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvProductosConsulta.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle9.BackColor = Color.FromArgb(15, 118, 110);
        dataGridViewCellStyle9.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle9.ForeColor = Color.White;
        dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(15, 118, 110);
        dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
        dgvProductosConsulta.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
        dgvProductosConsulta.ColumnHeadersHeight = 34;
        dgvProductosConsulta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvProductosConsulta.Columns.AddRange(new DataGridViewColumn[] { pIdProducto, pProducto, pCategoria, pPresentacion, pStock, pMinimo, pUltimoPrecio });
        dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle10.BackColor = Color.White;
        dataGridViewCellStyle10.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle10.ForeColor = Color.FromArgb(40, 40, 40);
        dataGridViewCellStyle10.SelectionBackColor = Color.FromArgb(204, 251, 241);
        dataGridViewCellStyle10.SelectionForeColor = Color.FromArgb(19, 78, 74);
        dataGridViewCellStyle10.WrapMode = DataGridViewTriState.False;
        dgvProductosConsulta.DefaultCellStyle = dataGridViewCellStyle10;
        dgvProductosConsulta.EnableHeadersVisualStyles = false;
        dgvProductosConsulta.GridColor = Color.FromArgb(226, 232, 240);
        dgvProductosConsulta.Location = new Point(3, 85);
        dgvProductosConsulta.MultiSelect = false;
        dgvProductosConsulta.Name = "dgvProductosConsulta";
        dgvProductosConsulta.ReadOnly = true;
        dgvProductosConsulta.RowHeadersVisible = false;
        dgvProductosConsulta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvProductosConsulta.Size = new Size(809, 540);
        dgvProductosConsulta.TabIndex = 24;
        dgvProductosConsulta.Theme = GridTheme.TealClean;
        dgvProductosConsulta.CellContentClick += dgvProductosConsulta_CellContentClick;
        // 
        // txtBuscarProducto
        // 
        txtBuscarProducto.BackColor = Color.White;
        txtBuscarProducto.BorderRadius = 7;
        txtBuscarProducto.Location = new Point(18, 40);
        txtBuscarProducto.Multiline = false;
        txtBuscarProducto.Name = "txtBuscarProducto";
        txtBuscarProducto.Padding = new Padding(10, 6, 10, 6);
        txtBuscarProducto.PasswordChar = '\0';
        txtBuscarProducto.Placeholder = "Ej. Acetaminofen";
        txtBuscarProducto.Size = new Size(390, 30);
        txtBuscarProducto.TabIndex = 25;
        txtBuscarProducto.UseSystemPasswordChar = false;
        // 
        // lblBuscarProducto
        // 
        lblBuscarProducto.AutoSize = true;
        lblBuscarProducto.ForeColor = Color.FromArgb(71, 85, 105);
        lblBuscarProducto.Location = new Point(18, 18);
        lblBuscarProducto.Name = "lblBuscarProducto";
        lblBuscarProducto.Size = new Size(94, 15);
        lblBuscarProducto.TabIndex = 26;
        lblBuscarProducto.Text = "Buscar producto";
        // 
        // lblTotal
        // 
        lblTotal.AutoSize = true;
        lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTotal.Location = new Point(700, 390);
        lblTotal.Name = "lblTotal";
        lblTotal.Size = new Size(96, 21);
        lblTotal.TabIndex = 23;
        lblTotal.Text = "Total: $0.00";
        // 
        // lblModoCompra
        // 
        lblModoCompra.AutoSize = true;
        lblModoCompra.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        lblModoCompra.ForeColor = Color.FromArgb(71, 85, 105);
        lblModoCompra.Location = new Point(30, 460);
        lblModoCompra.Name = "lblModoCompra";
        lblModoCompra.Size = new Size(0, 15);
        lblModoCompra.TabIndex = 25;
        lblModoCompra.Visible = false;
        // 
        // lblTitulo
        // 
        lblTitulo.AutoSize = true;
        lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitulo.Location = new Point(350, 12);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(254, 30);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "GESTION DE COMPRAS";
        // 
        // lblProveedor
        // 
        lblProveedor.AutoSize = true;
        lblProveedor.Location = new Point(30, 60);
        lblProveedor.Name = "lblProveedor";
        lblProveedor.Size = new Size(61, 15);
        lblProveedor.TabIndex = 1;
        lblProveedor.Text = "Proveedor";
        // 
        // lblFecha
        // 
        lblFecha.AutoSize = true;
        lblFecha.Location = new Point(320, 60);
        lblFecha.Name = "lblFecha";
        lblFecha.Size = new Size(38, 15);
        lblFecha.TabIndex = 2;
        lblFecha.Text = "Fecha";
        // 
        // lblProducto
        // 
        lblProducto.AutoSize = true;
        lblProducto.Location = new Point(30, 120);
        lblProducto.Name = "lblProducto";
        lblProducto.Size = new Size(56, 15);
        lblProducto.TabIndex = 3;
        lblProducto.Text = "Producto";
        // 
        // lblPresentacion
        // 
        lblPresentacion.AutoSize = true;
        lblPresentacion.Location = new Point(320, 120);
        lblPresentacion.Name = "lblPresentacion";
        lblPresentacion.Size = new Size(75, 15);
        lblPresentacion.TabIndex = 4;
        lblPresentacion.Text = "Presentacion";
        // 
        // lblCantidad
        // 
        lblCantidad.AutoSize = true;
        lblCantidad.Location = new Point(546, 122);
        lblCantidad.Name = "lblCantidad";
        lblCantidad.Size = new Size(55, 15);
        lblCantidad.TabIndex = 6;
        lblCantidad.Text = "Cantidad";
        // 
        // lblPrecio
        // 
        lblPrecio.AutoSize = true;
        lblPrecio.Location = new Point(650, 120);
        lblPrecio.Name = "lblPrecio";
        lblPrecio.Size = new Size(84, 15);
        lblPrecio.TabIndex = 7;
        lblPrecio.Text = "Precio compra";
        // 
        // lblObservaciones
        // 
        lblObservaciones.AutoSize = true;
        lblObservaciones.Location = new Point(30, 375);
        lblObservaciones.Name = "lblObservaciones";
        lblObservaciones.Size = new Size(84, 15);
        lblObservaciones.TabIndex = 8;
        lblObservaciones.Text = "Observaciones";
        // 
        // pIdProducto
        // 
        pIdProducto.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        pIdProducto.DataPropertyName = "ID_Producto";
        pIdProducto.FillWeight = 22.1544743F;
        pIdProducto.HeaderText = "ID";
        pIdProducto.Name = "pIdProducto";
        pIdProducto.ReadOnly = true;
        pIdProducto.Width = 80;
        // 
        // pProducto
        // 
        pProducto.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        pProducto.DataPropertyName = "Producto";
        pProducto.FillWeight = 131.028229F;
        pProducto.HeaderText = "Producto";
        pProducto.Name = "pProducto";
        pProducto.ReadOnly = true;
        pProducto.Width = 150;
        // 
        // pCategoria
        // 
        pCategoria.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        pCategoria.DataPropertyName = "Producto";
        pCategoria.FillWeight = 532.994934F;
        pCategoria.HeaderText = "Categoria";
        pCategoria.Name = "pCategoria";
        pCategoria.ReadOnly = true;
        pCategoria.Width = 150;
        // 
        // pPresentacion
        // 
        pPresentacion.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        pPresentacion.DataPropertyName = "Presentacion";
        pPresentacion.FillWeight = 7.91806F;
        pPresentacion.HeaderText = "Presentacion";
        pPresentacion.Name = "pPresentacion";
        pPresentacion.ReadOnly = true;
        pPresentacion.Width = 150;
        // 
        // pStock
        // 
        pStock.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        pStock.DataPropertyName = "StockActual";
        pStock.FillWeight = 1.7620548F;
        pStock.HeaderText = "Stock";
        pStock.Name = "pStock";
        pStock.ReadOnly = true;
        pStock.Width = 90;
        // 
        // pMinimo
        // 
        pMinimo.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        pMinimo.DataPropertyName = "StockMinimo";
        pMinimo.FillWeight = 1.96066177F;
        pMinimo.HeaderText = "Stock Minimo";
        pMinimo.Name = "pMinimo";
        pMinimo.ReadOnly = true;
        pMinimo.Width = 90;
        // 
        // pUltimoPrecio
        // 
        pUltimoPrecio.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        pUltimoPrecio.DataPropertyName = "UltimoPrecioCompra";
        pUltimoPrecio.FillWeight = 2.18170929F;
        pUltimoPrecio.HeaderText = "Ultimo Precio";
        pUltimoPrecio.Name = "pUltimoPrecio";
        pUltimoPrecio.ReadOnly = true;
        pUltimoPrecio.Width = 90;
        // 
        // CompraForm
        // 
        AutoScroll = true;
        ClientSize = new Size(1770, 700);
        Controls.Add(panelProductos);
        Controls.Add(lblTitulo);
        Controls.Add(lblProveedor);
        Controls.Add(lblFecha);
        Controls.Add(lblProducto);
        Controls.Add(lblPresentacion);
        Controls.Add(lblCantidad);
        Controls.Add(lblPrecio);
        Controls.Add(lblObservaciones);
        Controls.Add(cmbProveedor);
        Controls.Add(cmbProducto);
        Controls.Add(cmbPresentacion);
        Controls.Add(dtpFecha);
        Controls.Add(txtCantidad);
        Controls.Add(txtPrecio);
        Controls.Add(txtObservaciones);
        Controls.Add(btnAgregar);
        Controls.Add(btnQuitar);
        Controls.Add(btnGuardar);
        Controls.Add(btnLimpiar);
        Controls.Add(dgvDetalle);
        Controls.Add(dgvCompras);
        Controls.Add(lblTotal);
        Controls.Add(lblModoCompra);
        Name = "CompraForm";
        Text = "Compras";
        ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvCompras).EndInit();
        panelProductos.ResumeLayout(false);
        panelProductos.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvProductosConsulta).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
    private ModernComboBox cmbProveedor, cmbProducto, cmbPresentacion;
    private DateTimePicker dtpFecha;
    private ModernTextBox txtCantidad, txtPrecio, txtObservaciones, txtBuscarProducto;
    private ModernButton btnAgregar, btnQuitar, btnGuardar, btnLimpiar;
    private ModernDataGridView dgvDetalle, dgvCompras, dgvProductosConsulta;
    private Panel panelProductos;
    private Label lblTotal, lblModoCompra, lblTitulo, lblProveedor, lblFecha, lblProducto, lblPresentacion, lblCantidad, lblPrecio, lblObservaciones, lblBuscarProducto;
    private DataGridViewTextBoxColumn dProducto, dPresentacion, dUnidades, dCantidad, dPrecio, dSubtotal;
    private DataGridViewImageColumn dEliminar;
    private DataGridViewTextBoxColumn hId, hProveedor, hFecha, hTotal, hNotas;
    private DataGridViewImageColumn hCancelar;
    private DataGridViewTextBoxColumn pIdProducto;
    private DataGridViewTextBoxColumn pProducto;
    private DataGridViewTextBoxColumn pCategoria;
    private DataGridViewTextBoxColumn pPresentacion;
    private DataGridViewTextBoxColumn pStock;
    private DataGridViewTextBoxColumn pMinimo;
    private DataGridViewTextBoxColumn pUltimoPrecio;
}
