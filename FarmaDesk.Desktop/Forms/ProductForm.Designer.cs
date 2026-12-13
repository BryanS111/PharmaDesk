using FarmaDesk.Desktop.UI;

namespace FarmaDesk.Desktop.Forms.Productos
{
    partial class ProductForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new ModernLabel();
            txtNombre = new ModernTextBox();
            label2 = new ModernLabel();
            txtDescripcion = new ModernTextBox();
            label3 = new ModernLabel();
            cmbCategoria = new ModernComboBox();
            label4 = new ModernLabel();
            numStockMinimo = new NumericUpDown();
            label7 = new ModernLabel();
            cmbEstado = new ModernComboBox();
            txtBuscar = new ModernTextBox();
            label8 = new ModernLabel();
            btnNuevo = new ModernButton();
            btnGuardar = new ModernButton();
            btnLimpiar = new ModernButton();
            btnEliminar = new ModernButton();
            dgvProductos = new ModernDataGridView();
            ID = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            Categoria = new DataGridViewTextBoxColumn();
            Stock = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)numStockMinimo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 26);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(59, 15);
            label1.TabIndex = 0;
            label1.Text = "NOMBRE:";
            
            txtNombre.Location = new Point(33, 43);
            txtNombre.Margin = new Padding(2);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(406, 30);
            txtNombre.TabIndex = 1;
            
            label2.AutoSize = true;
            label2.Location = new Point(33, 78);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(84, 15);
            label2.TabIndex = 2;
            label2.Text = "DESCRIPCION:";
            label2.Click += label2_Click;
            
            txtDescripcion.Location = new Point(33, 95);
            txtDescripcion.Margin = new Padding(2);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(406, 65);
            txtDescripcion.TabIndex = 3;
            
            label3.AutoSize = true;
            label3.Location = new Point(33, 172);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(73, 15);
            label3.TabIndex = 4;
            label3.Text = "CATEGORIA:";
            label3.Click += label3_Click;
            
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(33, 188);
            cmbCategoria.Margin = new Padding(2);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(192, 23);
            cmbCategoria.TabIndex = 5;
            
            label4.AutoSize = true;
            label4.Location = new Point(246, 172);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(171, 15);
            label4.TabIndex = 6;
            label4.Text = "HUMBRAL DE STOCK MINIMO:";
            
            numStockMinimo.Location = new Point(246, 189);
            numStockMinimo.Margin = new Padding(2);
            numStockMinimo.Name = "numStockMinimo";
            numStockMinimo.Size = new Size(190, 23);
            numStockMinimo.TabIndex = 7;
            
            label7.AutoSize = true;
            label7.Location = new Point(468, 26);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(53, 15);
            label7.TabIndex = 12;
            label7.Text = "ESTADO:";
            
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(468, 43);
            cmbEstado.Margin = new Padding(2);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(352, 23);
            cmbEstado.TabIndex = 13;
            
            txtBuscar.Location = new Point(468, 111);
            txtBuscar.Margin = new Padding(2);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Placeholder = "Ingrese el nombre de Producto a buscar";
            txtBuscar.Size = new Size(352, 30);
            txtBuscar.TabIndex = 14;
           
            label8.AutoSize = true;
            label8.Location = new Point(468, 94);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(54, 15);
            label8.TabIndex = 15;
            label8.Text = "BUSCAR:";
            
            btnNuevo.Location = new Point(470, 240);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 26);
            btnNuevo.TabIndex = 16;
            btnNuevo.Text = "Nuevo";
            btnNuevo.Variant = ButtonVariant.Primary;
             
            btnGuardar.Location = new Point(561, 240);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 26);
            btnGuardar.TabIndex = 17;
            btnGuardar.Text = "Guardar";
            btnGuardar.Variant = ButtonVariant.Success;
            btnGuardar.Click += btnGuardar_Click_1;
            
            btnLimpiar.Location = new Point(655, 240);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 26);
            btnLimpiar.TabIndex = 18;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Variant = ButtonVariant.Secondary;
             
            btnEliminar.Location = new Point(745, 240);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 26);
            btnEliminar.TabIndex = 19;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Variant = ButtonVariant.Danger;
            
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.Columns.AddRange(new DataGridViewColumn[] { ID, Nombre, Categoria, Stock });
            dgvProductos.Location = new Point(33, 287);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.Size = new Size(787, 249);
            dgvProductos.TabIndex = 20;
            dgvProductos.Theme = GridTheme.TealClean;
           
            ID.HeaderText = "Id";
            ID.Name = "ID";
            ID.ReadOnly = true;
            
            Nombre.HeaderText = "Nombre";
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            Nombre.Width = 250;
             
            Categoria.HeaderText = "Categoria";
            Categoria.Name = "Categoria";
            Categoria.ReadOnly = true;
            Categoria.Width = 200;
            
            Stock.HeaderText = "Stock";
            Stock.Name = "Stock";
            Stock.ReadOnly = true;
            Stock.Width = 90;
             
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(974, 548);
            Controls.Add(dgvProductos);
            Controls.Add(btnEliminar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(label8);
            Controls.Add(txtBuscar);
            Controls.Add(cmbEstado);
            Controls.Add(label7);
            Controls.Add(numStockMinimo);
            Controls.Add(label4);
            Controls.Add(cmbCategoria);
            Controls.Add(label3);
            Controls.Add(txtDescripcion);
            Controls.Add(label2);
            Controls.Add(txtNombre);
            Controls.Add(label1);
            Margin = new Padding(2);
            Name = "ProductForm";
            Text = "PRODUCTOS - CRUD";
            WindowState = FormWindowState.Maximized;
            Load += ProductForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)numStockMinimo).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ModernLabel label1;
        private ModernTextBox txtNombre;
        private ModernLabel label2;
        private ModernTextBox txtDescripcion;
        private ModernLabel label3;
        private ModernComboBox cmbCategoria;
        private ModernLabel label4;
        private NumericUpDown numStockMinimo;
        private ModernLabel label7;
        private ModernComboBox cmbEstado;
        private ModernTextBox txtBuscar;
        private ModernLabel label8;
        private ModernButton btnNuevo;
        private ModernButton btnGuardar;
        private ModernButton btnLimpiar;
        private ModernButton btnEliminar;
        private ModernDataGridView dgvProductos;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Categoria;
        private DataGridViewTextBoxColumn Stock;
    }
}
