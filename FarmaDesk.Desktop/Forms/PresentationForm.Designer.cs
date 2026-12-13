using FarmaDesk.Desktop.UI;

namespace FarmaDesk.Desktop.Forms
{
    partial class PresentationForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            label1 = new ModernLabel();
            label2 = new ModernLabel();
            txtProducto = new ModernComboBox();
            textPresentacion = new ModernTextBox();
            numUnidades = new NumericUpDown();
            label3 = new ModernLabel();
            label4 = new ModernLabel();
            textBox1 = new ModernTextBox();
            cmbEstado = new ModernComboBox();
            label5 = new ModernLabel();
            btnEliminar = new ModernButton();
            btnLimpiar = new ModernButton();
            btnGuardar = new ModernButton();
            btnNuevo = new ModernButton();
            dataGrid_Presentacion = new ModernDataGridView();
            ID = new DataGridViewTextBoxColumn();
            Presentacion = new DataGridViewTextBoxColumn();
            Categoria = new DataGridViewTextBoxColumn();
            PVenta = new DataGridViewTextBoxColumn();
            Unidades = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewTextBoxColumn();
            label6 = new ModernLabel();
            ((System.ComponentModel.ISupportInitialize)numUnidades).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGrid_Presentacion).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.5F);
            label1.ForeColor = Color.FromArgb(71, 85, 105);
            label1.IsTitle = false;
            label1.Location = new Point(50, 59);
            label1.Name = "label1";
            label1.Size = new Size(61, 17);
            label1.TabIndex = 1;
            label1.Text = "Producto";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.5F);
            label2.ForeColor = Color.FromArgb(71, 85, 105);
            label2.IsTitle = false;
            label2.Location = new Point(472, 59);
            label2.Name = "label2";
            label2.Size = new Size(82, 17);
            label2.TabIndex = 2;
            label2.Text = "Presentación";
            // 
            // txtProducto
            // 
            txtProducto.BackColor = Color.White;
            txtProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            txtProducto.FlatStyle = FlatStyle.Flat;
            txtProducto.Font = new Font("Segoe UI", 9.5F);
            txtProducto.ForeColor = Color.FromArgb(30, 41, 59);
            txtProducto.Location = new Point(50, 76);
            txtProducto.Margin = new Padding(2);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(373, 25);
            txtProducto.TabIndex = 3;
            // 
            // textPresentacion
            // 
            textPresentacion.BackColor = Color.White;
            textPresentacion.BorderRadius = 7;
            textPresentacion.Location = new Point(472, 76);
            textPresentacion.Margin = new Padding(2);
            textPresentacion.Multiline = false;
            textPresentacion.Name = "textPresentacion";
            textPresentacion.Padding = new Padding(10, 6, 10, 6);
            textPresentacion.PasswordChar = '\0';
            textPresentacion.Placeholder = "";
            textPresentacion.Size = new Size(373, 30);
            textPresentacion.TabIndex = 4;
            textPresentacion.UseSystemPasswordChar = false;
            // 
            // numUnidades
            // 
            numUnidades.Location = new Point(472, 145);
            numUnidades.Margin = new Padding(2);
            numUnidades.Name = "numUnidades";
            numUnidades.Size = new Size(240, 23);
            numUnidades.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.5F);
            label3.ForeColor = Color.FromArgb(71, 85, 105);
            label3.IsTitle = false;
            label3.Location = new Point(472, 128);
            label3.Name = "label3";
            label3.Size = new Size(63, 17);
            label3.TabIndex = 9;
            label3.Text = "Unidades";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.5F);
            label4.ForeColor = Color.FromArgb(71, 85, 105);
            label4.IsTitle = false;
            label4.Location = new Point(53, 128);
            label4.Name = "label4";
            label4.Size = new Size(79, 17);
            label4.TabIndex = 10;
            label4.Text = "Precio venta";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.White;
            textBox1.BorderRadius = 7;
            textBox1.Location = new Point(50, 145);
            textBox1.Margin = new Padding(2);
            textBox1.Multiline = false;
            textBox1.Name = "textBox1";
            textBox1.Padding = new Padding(10, 6, 10, 6);
            textBox1.PasswordChar = '\0';
            textBox1.Placeholder = "";
            textBox1.Size = new Size(373, 30);
            textBox1.TabIndex = 11;
            textBox1.UseSystemPasswordChar = false;
            // 
            // cmbEstado
            // 
            cmbEstado.BackColor = Color.White;
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FlatStyle = FlatStyle.Flat;
            cmbEstado.Font = new Font("Segoe UI", 9.5F);
            cmbEstado.ForeColor = Color.FromArgb(30, 41, 59);
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(50, 202);
            cmbEstado.Margin = new Padding(2);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(373, 25);
            cmbEstado.TabIndex = 14;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.5F);
            label5.ForeColor = Color.FromArgb(71, 85, 105);
            label5.IsTitle = false;
            label5.Location = new Point(50, 185);
            label5.Name = "label5";
            label5.Size = new Size(48, 17);
            label5.TabIndex = 15;
            label5.Text = "Estado";
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(239, 68, 68);
            btnEliminar.BorderRadius = 8;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(752, 201);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 23;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Variant = ButtonVariant.Danger;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(226, 232, 240);
            btnLimpiar.BorderRadius = 8;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.FromArgb(30, 41, 59);
            btnLimpiar.Location = new Point(660, 201);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 22;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Variant = ButtonVariant.Secondary;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(16, 185, 129);
            btnGuardar.BorderRadius = 8;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(566, 201);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 21;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Variant = ButtonVariant.Success;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.FromArgb(20, 184, 166);
            btnNuevo.BorderRadius = 8;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNuevo.ForeColor = Color.White;
            btnNuevo.Location = new Point(475, 202);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 23);
            btnNuevo.TabIndex = 20;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Variant = ButtonVariant.Primary;
            // 
            // dataGrid_Presentacion
            // 
            dataGrid_Presentacion.AllowUserToAddRows = false;
            dataGrid_Presentacion.AllowUserToDeleteRows = false;
            dataGrid_Presentacion.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 253, 250);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(40, 40, 40);
            dataGrid_Presentacion.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGrid_Presentacion.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGrid_Presentacion.BackgroundColor = Color.White;
            dataGrid_Presentacion.BorderStyle = BorderStyle.None;
            dataGrid_Presentacion.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGrid_Presentacion.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(15, 118, 110);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(15, 118, 110);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGrid_Presentacion.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGrid_Presentacion.ColumnHeadersHeight = 34;
            dataGrid_Presentacion.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGrid_Presentacion.Columns.AddRange(new DataGridViewColumn[] { ID, Presentacion, Categoria, PVenta, Unidades, Estado });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(40, 40, 40);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(204, 251, 241);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(19, 78, 74);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGrid_Presentacion.DefaultCellStyle = dataGridViewCellStyle3;
            dataGrid_Presentacion.EnableHeadersVisualStyles = false;
            dataGrid_Presentacion.GridColor = Color.FromArgb(226, 232, 240);
            dataGrid_Presentacion.Location = new Point(26, 275);
            dataGrid_Presentacion.MultiSelect = false;
            dataGrid_Presentacion.Name = "dataGrid_Presentacion";
            dataGrid_Presentacion.ReadOnly = true;
            dataGrid_Presentacion.RowHeadersVisible = false;
            dataGrid_Presentacion.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGrid_Presentacion.Size = new Size(892, 249);
            dataGrid_Presentacion.TabIndex = 24;
            dataGrid_Presentacion.Theme = GridTheme.TealClean;
            dataGrid_Presentacion.CellContentClick += dataGridView1_CellContentClick;
            // 
            // ID
            // 
            ID.HeaderText = "Id";
            ID.Name = "ID";
            ID.ReadOnly = true;
            // 
            // Presentacion
            // 
            Presentacion.HeaderText = "Presentacion";
            Presentacion.Name = "Presentacion";
            Presentacion.ReadOnly = true;
            // 
            // Categoria
            // 
            Categoria.HeaderText = "Categoria";
            Categoria.Name = "Categoria";
            Categoria.ReadOnly = true;
            // 
            // PVenta
            // 
            PVenta.HeaderText = "Precio Venta";
            PVenta.Name = "PVenta";
            PVenta.ReadOnly = true;
            // 
            // Unidades
            // 
            Unidades.HeaderText = "Unidades";
            Unidades.Name = "Unidades";
            Unidades.ReadOnly = true;
            // 
            // Estado
            // 
            Estado.HeaderText = "Estado";
            Estado.Name = "Estado";
            Estado.ReadOnly = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(71, 85, 105);
            label6.IsTitle = false;
            label6.Location = new Point(311, 9);
            label6.Name = "label6";
            label6.Size = new Size(321, 30);
            label6.TabIndex = 43;
            label6.Text = "GESTIÓN DE PRESENTACIONES";
            // 
            // PresentationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(930, 560);
            Controls.Add(label6);
            Controls.Add(dataGrid_Presentacion);
            Controls.Add(btnEliminar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(label5);
            Controls.Add(cmbEstado);
            Controls.Add(textBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(numUnidades);
            Controls.Add(textPresentacion);
            Controls.Add(txtProducto);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "PresentationForm";
            Text = "PresentationForm";
            Load += PresentationForm_Load_2;
            ((System.ComponentModel.ISupportInitialize)numUnidades).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGrid_Presentacion).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ModernLabel label1;
        private ModernLabel label2;
        private ModernComboBox txtProducto;
        private ModernTextBox textPresentacion;
        private NumericUpDown numUnidades;
        private ModernLabel label3;
        private ModernLabel label4;
        private ModernTextBox textBox1;
        private ModernComboBox cmbEstado;
        private ModernLabel label5;
        private ModernButton btnEliminar;
        private ModernButton btnLimpiar;
        private ModernButton btnGuardar;
        private ModernButton btnNuevo;
        private ModernDataGridView dataGrid_Presentacion;
        private ModernLabel label6;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn Presentacion;
        private DataGridViewTextBoxColumn Categoria;
        private DataGridViewTextBoxColumn PVenta;
        private DataGridViewTextBoxColumn Unidades;
        private DataGridViewTextBoxColumn Estado;
    }
}
