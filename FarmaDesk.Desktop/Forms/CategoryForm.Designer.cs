using FarmaDesk.Desktop.UI;

namespace FarmaDesk.Desktop.Forms
{
    partial class CategoryForm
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
            label3 = new Label();
            label4 = new Label();
            txtCategoria = new ModernTextBox();
            textDescripcion = new ModernTextBox();
            btnNuevo = new ModernButton();
            btnGuardar = new ModernButton();
            dataGrid_Categoria = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            Categoria = new DataGridViewTextBoxColumn();
            Descripcion = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewTextBoxColumn();
            edit = new DataGridViewImageColumn();
            delete = new DataGridViewImageColumn();
            label1 = new Label();
            cmbEstado = new ModernComboBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGrid_Categoria).BeginInit();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(71, 85, 105);
            label3.Location = new Point(110, 121);
            label3.Name = "label3";
            label3.Size = new Size(65, 17);
            label3.TabIndex = 2;
            label3.Text = "Categoria";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(71, 85, 105);
            label4.Location = new Point(110, 172);
            label4.Name = "label4";
            label4.Size = new Size(76, 17);
            label4.TabIndex = 3;
            label4.Text = "Descripcion";
            // 
            // txtCategoria
            // 
            txtCategoria.BackColor = Color.White;
            txtCategoria.BorderRadius = 7;
            txtCategoria.Location = new Point(203, 112);
            txtCategoria.Margin = new Padding(2);
            txtCategoria.Multiline = false;
            txtCategoria.Name = "txtCategoria";
            txtCategoria.Padding = new Padding(10, 7, 10, 7);
            txtCategoria.PasswordChar = '\0';
            txtCategoria.Placeholder = "";
            txtCategoria.Size = new Size(406, 26);
            txtCategoria.TabIndex = 4;
            txtCategoria.UseSystemPasswordChar = false;
            // 
            // textDescripcion
            // 
            textDescripcion.BackColor = Color.White;
            textDescripcion.BorderRadius = 7;
            textDescripcion.Location = new Point(203, 169);
            textDescripcion.Margin = new Padding(2);
            textDescripcion.Multiline = false;
            textDescripcion.Name = "textDescripcion";
            textDescripcion.Padding = new Padding(10, 7, 10, 7);
            textDescripcion.PasswordChar = '\0';
            textDescripcion.Placeholder = "";
            textDescripcion.Size = new Size(406, 26);
            textDescripcion.TabIndex = 5;
            textDescripcion.UseSystemPasswordChar = false;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.FromArgb(20, 184, 166);
            btnNuevo.BorderRadius = 8;
            btnNuevo.FlatAppearance.BorderSize = 0;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNuevo.ForeColor = Color.White;
            btnNuevo.Location = new Point(647, 107);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(100, 39);
            btnNuevo.TabIndex = 17;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Variant = ButtonVariant.Primary;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(16, 185, 129);
            btnGuardar.BorderRadius = 8;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(647, 168);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(100, 39);
            btnGuardar.TabIndex = 18;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Variant = ButtonVariant.Success;
            // 
            // dataGrid_Categoria
            // 
            dataGrid_Categoria.AllowUserToAddRows = false;
            dataGrid_Categoria.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 253, 250);
            dataGrid_Categoria.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGrid_Categoria.BackgroundColor = Color.White;
            dataGrid_Categoria.BorderStyle = BorderStyle.None;
            dataGrid_Categoria.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGrid_Categoria.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(15, 118, 110);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGrid_Categoria.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGrid_Categoria.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGrid_Categoria.Columns.AddRange(new DataGridViewColumn[] { Id, Categoria, Descripcion, Estado, edit, delete });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(204, 251, 241);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(19, 78, 74);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGrid_Categoria.DefaultCellStyle = dataGridViewCellStyle3;
            dataGrid_Categoria.EnableHeadersVisualStyles = false;
            dataGrid_Categoria.GridColor = Color.FromArgb(226, 232, 240);
            dataGrid_Categoria.Location = new Point(101, 260);
            dataGrid_Categoria.MultiSelect = false;
            dataGrid_Categoria.Name = "dataGrid_Categoria";
            dataGrid_Categoria.ReadOnly = true;
            dataGrid_Categoria.RowHeadersVisible = false;
            dataGrid_Categoria.RowTemplate.Height = 30;
            dataGrid_Categoria.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGrid_Categoria.Size = new Size(732, 243);
            dataGrid_Categoria.TabIndex = 21;
            // 
            // Id
            // 
            Id.HeaderText = "Id";
            Id.Name = "Id";
            Id.ReadOnly = true;
            // 
            // Categoria
            // 
            Categoria.HeaderText = "Categoria";
            Categoria.Name = "Categoria";
            Categoria.ReadOnly = true;
            Categoria.Width = 150;
            // 
            // Descripcion
            // 
            Descripcion.HeaderText = "Descripcion";
            Descripcion.Name = "Descripcion";
            Descripcion.ReadOnly = true;
            Descripcion.Width = 300;
            // 
            // Estado
            // 
            Estado.HeaderText = "Estado";
            Estado.Name = "Estado";
            Estado.ReadOnly = true;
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
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(15, 23, 42);
            label1.Location = new Point(216, 37);
            label1.Name = "label1";
            label1.Size = new Size(482, 30);
            label1.TabIndex = 22;
            label1.Text = "GESTIÓN DE CATEGORÍAS DE MEDICAMENTOS ";
            label1.Click += label1_Click;
            // 
            // cmbEstado
            // 
            cmbEstado.BackColor = Color.White;
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FlatStyle = FlatStyle.Flat;
            cmbEstado.Font = new Font("Segoe UI", 9.5F);
            cmbEstado.ForeColor = Color.FromArgb(30, 41, 59);
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(203, 212);
            cmbEstado.Margin = new Padding(2);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(154, 25);
            cmbEstado.TabIndex = 24;
            cmbEstado.SelectedIndexChanged += cmbEstado_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(71, 85, 105);
            label2.Location = new Point(110, 215);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(48, 17);
            label2.TabIndex = 23;
            label2.Text = "Estado";
            // 
            // CategoryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(914, 600);
            Controls.Add(cmbEstado);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGrid_Categoria);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(textDescripcion);
            Controls.Add(txtCategoria);
            Controls.Add(label4);
            Controls.Add(label3);
            Font = new Font("Segoe UI", 9.5F);
            Name = "CategoryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Category";
            Load += CategoryForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)dataGrid_Categoria).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label3;
        private Label label4;
        private ModernTextBox txtCategoria;
        private ModernTextBox textDescripcion;
        private ModernButton btnNuevo;
        private ModernButton btnGuardar;
        private DataGridView dataGrid_Categoria;
        private Label label1;
        private ModernComboBox cmbEstado;
        private Label label2;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn Categoria;
        private DataGridViewTextBoxColumn Descripcion;
        private DataGridViewTextBoxColumn Estado;
        private DataGridViewImageColumn edit;
        private DataGridViewImageColumn delete;
    }
}
