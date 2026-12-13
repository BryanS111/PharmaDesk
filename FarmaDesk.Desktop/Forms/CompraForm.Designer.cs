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
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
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
        lblTotal = new Label();
        lblTitulo = new Label();
        lblProveedor = new Label();
        lblFecha = new Label();
        lblProducto = new Label();
        lblPresentacion = new Label();
        lblCantidad = new Label();
        lblPrecio = new Label();
        lblObservaciones = new Label();
        ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvCompras).BeginInit();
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
        dtpFecha.Location = new Point(320, 80);
        dtpFecha.Name = "dtpFecha";
        dtpFecha.Size = new Size(220, 23);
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
        dgvDetalle.ColumnHeadersHeight = 34;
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
        dgvCompras.Columns.AddRange(new DataGridViewColumn[] { hId, hProveedor, hFecha, hTotal, hNotas });
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.BackColor = Color.White;
        dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle6.ForeColor = Color.FromArgb(40, 40, 40);
        dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(204, 251, 241);
        dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(19, 78, 74);
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
        dgvCompras.DefaultCellStyle = dataGridViewCellStyle6;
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
        // lblTotal
        // 
        lblTotal.AutoSize = true;
        lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTotal.Location = new Point(700, 390);
        lblTotal.Name = "lblTotal";
        lblTotal.Size = new Size(50, 21);
        lblTotal.TabIndex = 23;
        lblTotal.Text = "$0.00";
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
        // CompraForm
        // 
        AutoScroll = true;
        ClientSize = new Size(950, 700);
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
        Name = "CompraForm";
        Text = "Compras";
        ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvCompras).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
    private ModernComboBox cmbProveedor, cmbProducto, cmbPresentacion; private DateTimePicker dtpFecha; private ModernTextBox txtCantidad, txtPrecio, txtObservaciones; private ModernButton btnAgregar, btnQuitar, btnGuardar, btnLimpiar; private ModernDataGridView dgvDetalle, dgvCompras; private Label lblTotal, lblTitulo, lblProveedor, lblFecha, lblProducto, lblPresentacion, lblCantidad, lblPrecio, lblObservaciones; private DataGridViewTextBoxColumn dProducto, dPresentacion, dUnidades, dCantidad, dPrecio, dSubtotal; private DataGridViewImageColumn dEliminar; private DataGridViewTextBoxColumn hId, hProveedor, hFecha, hTotal, hNotas;
}
