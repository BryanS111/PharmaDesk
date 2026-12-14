using FarmaDesk.Desktop.UI;

namespace FarmaDesk.Desktop.Forms
{
    partial class SupplierForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            dataGrid_Proveedor = new ModernDataGridView();
            ID = new DataGridViewTextBoxColumn();
            Proveedor = new DataGridViewTextBoxColumn();
            Telefono = new DataGridViewTextBoxColumn();
            Direccion = new DataGridViewTextBoxColumn();
            Correo = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewTextBoxColumn();
            NIT = new DataGridViewTextBoxColumn();
            NRC = new DataGridViewTextBoxColumn();
            edit = new DataGridViewImageColumn();
            delete = new DataGridViewImageColumn();
            btnLimpiar = new ModernButton();
            btnGuardar = new ModernButton();
            btnNuevo = new ModernButton();
            label8 = new Label();
            cmbEstado = new ModernComboBox();
            label7 = new Label();
            txtNRC = new ModernTextBox();
            txtTelefono = new ModernTextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            txtDireccion = new ModernTextBox();
            label2 = new Label();
            txtProveedor = new ModernTextBox();
            label1 = new Label();
            textCorreo = new ModernTextBox();
            textNIT = new ModernTextBox();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGrid_Proveedor).BeginInit();
            SuspendLayout();
            // 
            // dataGrid_Proveedor
            // 
            dataGrid_Proveedor.AllowUserToAddRows = false;
            dataGrid_Proveedor.AllowUserToDeleteRows = false;
            dataGrid_Proveedor.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 253, 250);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(40, 40, 40);
            dataGrid_Proveedor.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGrid_Proveedor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGrid_Proveedor.BackgroundColor = Color.White;
            dataGrid_Proveedor.BorderStyle = BorderStyle.None;
            dataGrid_Proveedor.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGrid_Proveedor.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(15, 118, 110);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(15, 118, 110);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGrid_Proveedor.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGrid_Proveedor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGrid_Proveedor.Columns.AddRange(new DataGridViewColumn[] { ID, Proveedor, Telefono, Direccion, Correo, Estado, NIT, NRC, edit, delete });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(40, 40, 40);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(204, 251, 241);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(19, 78, 74);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGrid_Proveedor.DefaultCellStyle = dataGridViewCellStyle3;
            dataGrid_Proveedor.EnableHeadersVisualStyles = false;
            dataGrid_Proveedor.GridColor = Color.FromArgb(226, 232, 240);
            dataGrid_Proveedor.Location = new Point(40, 288);
            dataGrid_Proveedor.MultiSelect = false;
            dataGrid_Proveedor.Name = "dataGrid_Proveedor";
            dataGrid_Proveedor.ReadOnly = true;
            dataGrid_Proveedor.RowHeadersVisible = false;
            dataGrid_Proveedor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGrid_Proveedor.Size = new Size(853, 249);
            dataGrid_Proveedor.TabIndex = 41;
            dataGrid_Proveedor.Theme = GridTheme.TealClean;
            // 
            // ID
            // 
            ID.HeaderText = "Id";
            ID.Name = "ID";
            ID.ReadOnly = true;
            // 
            // Proveedor
            // 
            Proveedor.HeaderText = "Proveedor";
            Proveedor.Name = "Proveedor";
            Proveedor.ReadOnly = true;
            // 
            // Telefono
            // 
            Telefono.HeaderText = "Teléfono";
            Telefono.Name = "Telefono";
            Telefono.ReadOnly = true;
            // 
            // Direccion
            // 
            Direccion.HeaderText = "Dirección";
            Direccion.Name = "Direccion";
            Direccion.ReadOnly = true;
            // 
            // Correo
            // 
            Correo.HeaderText = "Corro";
            Correo.Name = "Correo";
            Correo.ReadOnly = true;
            // 
            // Estado
            // 
            Estado.HeaderText = "Estado";
            Estado.Name = "Estado";
            Estado.ReadOnly = true;
            // 
            // NIT
            // 
            NIT.HeaderText = "NIT";
            NIT.Name = "NIT";
            NIT.ReadOnly = true;
            // 
            // NRC
            // 
            NRC.HeaderText = "NRC";
            NRC.Name = "NRC";
            NRC.ReadOnly = true;
            // 
            // edit
            // 
            edit.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            edit.HeaderText = "";
            edit.Image = Properties.Resources.editar;
            edit.ImageLayout = DataGridViewImageCellLayout.Zoom;
            edit.MinimumWidth = 35;
            edit.Name = "edit";
            edit.ReadOnly = true;
            edit.Resizable = DataGridViewTriState.False;
            edit.Width = 40;
            // 
            // delete
            // 
            delete.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            delete.HeaderText = "";
            delete.Image = Properties.Resources.eliminar;
            delete.ImageLayout = DataGridViewImageCellLayout.Zoom;
            delete.MinimumWidth = 35;
            delete.Name = "delete";
            delete.ReadOnly = true;
            delete.Resizable = DataGridViewTriState.False;
            delete.Width = 40;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(226, 232, 240);
            btnLimpiar.BorderRadius = 8;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.FromArgb(30, 41, 59);
            btnLimpiar.Location = new Point(710, 220);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 39;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Variant = ButtonVariant.Secondary;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(16, 185, 129);
            btnGuardar.BorderRadius = 8;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(616, 220);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 38;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Variant = ButtonVariant.Success;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.FromArgb(20, 184, 166);
            btnNuevo.BorderRadius = 8;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNuevo.ForeColor = Color.White;
            btnNuevo.Location = new Point(525, 221);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 23);
            btnNuevo.TabIndex = 37;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Variant = ButtonVariant.Primary;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(567, 105);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(43, 15);
            label8.TabIndex = 36;
            label8.Text = "Correo";
            // 
            // cmbEstado
            // 
            cmbEstado.BackColor = Color.White;
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FlatStyle = FlatStyle.Flat;
            cmbEstado.Font = new Font("Segoe UI", 9.5F);
            cmbEstado.ForeColor = Color.FromArgb(30, 41, 59);
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(565, 176);
            cmbEstado.Margin = new Padding(2);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(192, 25);
            cmbEstado.TabIndex = 34;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(565, 57);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(53, 15);
            label7.TabIndex = 33;
            label7.Text = "Teléfono";
            // 
            // txtNRC
            // 
            txtNRC.BackColor = Color.White;
            txtNRC.BorderRadius = 7;
            txtNRC.Location = new Point(293, 220);
            txtNRC.Margin = new Padding(2);
            txtNRC.Multiline = false;
            txtNRC.Name = "txtNRC";
            txtNRC.Padding = new Padding(10, 6, 10, 6);
            txtNRC.PasswordChar = '\0';
            txtNRC.Placeholder = "";
            txtNRC.Size = new Size(192, 24);
            txtNRC.TabIndex = 32;
            txtNRC.UseSystemPasswordChar = false;
            // 
            // txtTelefono
            // 
            txtTelefono.BackColor = Color.White;
            txtTelefono.BorderRadius = 7;
            txtTelefono.Location = new Point(567, 74);
            txtTelefono.Margin = new Padding(2);
            txtTelefono.Multiline = false;
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Padding = new Padding(10, 6, 10, 6);
            txtTelefono.PasswordChar = '\0';
            txtTelefono.Placeholder = "";
            txtTelefono.Size = new Size(192, 29);
            txtTelefono.TabIndex = 31;
            txtTelefono.UseSystemPasswordChar = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(565, 159);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(42, 15);
            label5.TabIndex = 29;
            label5.Text = "Estado";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(293, 203);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(31, 15);
            label4.TabIndex = 27;
            label4.Text = "NRC";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(80, 203);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(26, 15);
            label3.TabIndex = 25;
            label3.Text = "NIT";
            // 
            // txtDireccion
            // 
            txtDireccion.BackColor = Color.White;
            txtDireccion.BorderRadius = 7;
            txtDireccion.Location = new Point(80, 122);
            txtDireccion.Margin = new Padding(2);
            txtDireccion.Multiline = true;
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Padding = new Padding(10, 6, 10, 6);
            txtDireccion.PasswordChar = '\0';
            txtDireccion.Placeholder = "";
            txtDireccion.Size = new Size(406, 69);
            txtDireccion.TabIndex = 24;
            txtDireccion.UseSystemPasswordChar = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(80, 105);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 23;
            label2.Text = "Dirección";
            // 
            // txtProveedor
            // 
            txtProveedor.BackColor = Color.White;
            txtProveedor.BorderRadius = 7;
            txtProveedor.Location = new Point(80, 74);
            txtProveedor.Margin = new Padding(2);
            txtProveedor.Multiline = false;
            txtProveedor.Name = "txtProveedor";
            txtProveedor.Padding = new Padding(10, 6, 10, 6);
            txtProveedor.PasswordChar = '\0';
            txtProveedor.Placeholder = "";
            txtProveedor.Size = new Size(406, 29);
            txtProveedor.TabIndex = 22;
            txtProveedor.UseSystemPasswordChar = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(80, 57);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(61, 15);
            label1.TabIndex = 21;
            label1.Text = "Proveedor";
            // 
            // textCorreo
            // 
            textCorreo.BackColor = Color.White;
            textCorreo.BorderRadius = 7;
            textCorreo.Location = new Point(565, 122);
            textCorreo.Margin = new Padding(2);
            textCorreo.Multiline = false;
            textCorreo.Name = "textCorreo";
            textCorreo.Padding = new Padding(10, 6, 10, 6);
            textCorreo.PasswordChar = '\0';
            textCorreo.Placeholder = "";
            textCorreo.Size = new Size(194, 25);
            textCorreo.TabIndex = 42;
            textCorreo.UseSystemPasswordChar = false;
            // 
            // textNIT
            // 
            textNIT.BackColor = Color.White;
            textNIT.BorderRadius = 7;
            textNIT.Location = new Point(80, 220);
            textNIT.Margin = new Padding(2);
            textNIT.Multiline = false;
            textNIT.Name = "textNIT";
            textNIT.Padding = new Padding(10, 6, 10, 6);
            textNIT.PasswordChar = '\0';
            textNIT.Placeholder = "";
            textNIT.Size = new Size(192, 24);
            textNIT.TabIndex = 43;
            textNIT.UseSystemPasswordChar = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(319, 9);
            label6.Name = "label6";
            label6.Size = new Size(288, 30);
            label6.TabIndex = 44;
            label6.Text = "GESTIÓN DE PROVEEDORES";
            // 
            // SupplierForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(921, 549);
            Controls.Add(label6);
            Controls.Add(textNIT);
            Controls.Add(textCorreo);
            Controls.Add(dataGrid_Proveedor);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(label8);
            Controls.Add(cmbEstado);
            Controls.Add(label7);
            Controls.Add(txtNRC);
            Controls.Add(txtTelefono);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtDireccion);
            Controls.Add(label2);
            Controls.Add(txtProveedor);
            Controls.Add(label1);
            Name = "SupplierForm";
            Text = "SupplierForm1";
            ((System.ComponentModel.ISupportInitialize)dataGrid_Proveedor).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ModernDataGridView dataGrid_Proveedor;
        private ModernButton btnLimpiar;
        private ModernButton btnGuardar;
        private ModernButton btnNuevo;
        private Label label8;
        private ModernComboBox cmbEstado;
        private Label label7;
        private ModernTextBox txtNRC;
        private ModernTextBox txtTelefono;
        private Label label5;
        private Label label4;
        private Label label3;
        private ModernTextBox txtDireccion;
        private Label label2;
        private ModernTextBox txtProveedor;
        private Label label1;
        private ModernTextBox textCorreo;
        private ModernTextBox textNIT;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn Proveedor;
        private DataGridViewTextBoxColumn Telefono;
        private DataGridViewTextBoxColumn Direccion;
        private DataGridViewTextBoxColumn Correo;
        private DataGridViewTextBoxColumn Estado;
        private DataGridViewTextBoxColumn NIT;
        private DataGridViewTextBoxColumn NRC;
        private DataGridViewImageColumn edit;
        private DataGridViewImageColumn delete;
        private Label label6;
    }
}
