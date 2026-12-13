using FarmaDesk.Desktop.UI;

namespace FarmaDesk.Desktop.Forms
{
    partial class RoleForm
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
            dataGrid_Rol = new ModernDataGridView();
            btnEliminar = new ModernButton();
            btnLimpiar = new ModernButton();
            btnGuardar = new ModernButton();
            btnNuevo = new ModernButton();
            textDescripcion = new ModernTextBox();
            txtRol = new ModernTextBox();
            label4 = new ModernLabel();
            label3 = new ModernLabel();
            label6 = new ModernLabel();
            cmbEstado = new ModernComboBox();
            label7 = new ModernLabel();
            ((System.ComponentModel.ISupportInitialize)dataGrid_Rol).BeginInit();
            SuspendLayout();
            // 
            // dataGrid_Rol
            // 
            dataGrid_Rol.AllowUserToAddRows = false;
            dataGrid_Rol.AllowUserToDeleteRows = false;
            dataGrid_Rol.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 253, 250);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(40, 40, 40);
            dataGrid_Rol.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGrid_Rol.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGrid_Rol.BackgroundColor = Color.White;
            dataGrid_Rol.BorderStyle = BorderStyle.None;
            dataGrid_Rol.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGrid_Rol.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(15, 118, 110);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(15, 118, 110);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGrid_Rol.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGrid_Rol.ColumnHeadersHeight = 34;
            dataGrid_Rol.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(40, 40, 40);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(204, 251, 241);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(19, 78, 74);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGrid_Rol.DefaultCellStyle = dataGridViewCellStyle3;
            dataGrid_Rol.EnableHeadersVisualStyles = false;
            dataGrid_Rol.GridColor = Color.FromArgb(226, 232, 240);
            dataGrid_Rol.Location = new Point(106, 213);
            dataGrid_Rol.MultiSelect = false;
            dataGrid_Rol.Name = "dataGrid_Rol";
            dataGrid_Rol.ReadOnly = true;
            dataGrid_Rol.RowHeadersVisible = false;
            dataGrid_Rol.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGrid_Rol.Size = new Size(708, 214);
            dataGrid_Rol.TabIndex = 30;
            dataGrid_Rol.Theme = GridTheme.TealClean;
            dataGrid_Rol.CellContentClick += dataGrid_Rol_CellContentClick;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.FromArgb(239, 68, 68);
            btnEliminar.BorderRadius = 8;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(887, 135);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 26);
            btnEliminar.TabIndex = 29;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Variant = ButtonVariant.Danger;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.FromArgb(226, 232, 240);
            btnLimpiar.BorderRadius = 8;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.FromArgb(30, 41, 59);
            btnLimpiar.Location = new Point(790, 82);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 26);
            btnLimpiar.TabIndex = 28;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Variant = ButtonVariant.Secondary;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(16, 185, 129);
            btnGuardar.BorderRadius = 8;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(790, 136);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 26);
            btnGuardar.TabIndex = 27;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Variant = ButtonVariant.Success;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = Color.FromArgb(20, 184, 166);
            btnNuevo.BorderRadius = 8;
            btnNuevo.FlatStyle = FlatStyle.Flat;
            btnNuevo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNuevo.ForeColor = Color.White;
            btnNuevo.Location = new Point(887, 83);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 26);
            btnNuevo.TabIndex = 26;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Variant = ButtonVariant.Primary;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // textDescripcion
            // 
            textDescripcion.BackColor = Color.White;
            textDescripcion.BorderRadius = 7;
            textDescripcion.Location = new Point(208, 133);
            textDescripcion.Margin = new Padding(2);
            textDescripcion.Multiline = false;
            textDescripcion.Name = "textDescripcion";
            textDescripcion.Padding = new Padding(10, 6, 10, 6);
            textDescripcion.PasswordChar = '\0';
            textDescripcion.Placeholder = "";
            textDescripcion.Size = new Size(406, 30);
            textDescripcion.TabIndex = 25;
            textDescripcion.UseSystemPasswordChar = false;
            textDescripcion.TextChanged += textDescripcion_TextChanged;
            // 
            // txtRol
            // 
            txtRol.BackColor = Color.White;
            txtRol.BorderRadius = 7;
            txtRol.Location = new Point(208, 83);
            txtRol.Margin = new Padding(2);
            txtRol.Multiline = false;
            txtRol.Name = "txtRol";
            txtRol.Padding = new Padding(10, 6, 10, 6);
            txtRol.PasswordChar = '\0';
            txtRol.Placeholder = "";
            txtRol.Size = new Size(406, 30);
            txtRol.TabIndex = 24;
            txtRol.UseSystemPasswordChar = false;
            txtRol.TextChanged += txtRol_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.5F);
            label4.ForeColor = Color.FromArgb(71, 85, 105);
            label4.IsTitle = false;
            label4.Location = new Point(115, 136);
            label4.Name = "label4";
            label4.Size = new Size(76, 17);
            label4.TabIndex = 23;
            label4.Text = "Descripcion";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.5F);
            label3.ForeColor = Color.FromArgb(71, 85, 105);
            label3.IsTitle = false;
            label3.Location = new Point(115, 91);
            label3.Name = "label3";
            label3.Size = new Size(27, 17);
            label3.TabIndex = 22;
            label3.Text = "Rol";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(15, 23, 42);
            label6.IsTitle = true;
            label6.Location = new Point(376, 24);
            label6.Name = "label6";
            label6.Size = new Size(155, 21);
            label6.TabIndex = 44;
            label6.Text = "GESTIÓN DE ROLES";
            // 
            // cmbEstado
            // 
            cmbEstado.BackColor = Color.White;
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FlatStyle = FlatStyle.Flat;
            cmbEstado.Font = new Font("Segoe UI", 9.5F);
            cmbEstado.ForeColor = Color.FromArgb(30, 41, 59);
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(630, 136);
            cmbEstado.Margin = new Padding(2);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(126, 25);
            cmbEstado.TabIndex = 46;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.5F);
            label7.ForeColor = Color.FromArgb(71, 85, 105);
            label7.IsTitle = false;
            label7.Location = new Point(630, 119);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(58, 17);
            label7.TabIndex = 45;
            label7.Text = "ESTADO:";
            // 
            // RoleForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(917, 526);
            Controls.Add(cmbEstado);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(dataGrid_Rol);
            Controls.Add(btnEliminar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(textDescripcion);
            Controls.Add(txtRol);
            Controls.Add(label4);
            Controls.Add(label3);
            Name = "RoleForm";
            Text = "RoleForm";
            Load += RoleForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)dataGrid_Rol).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ModernDataGridView dataGrid_Rol;
        private ModernButton btnEliminar;
        private ModernButton btnLimpiar;
        private ModernButton btnGuardar;
        private ModernButton btnNuevo;
        private ModernTextBox textDescripcion;
        private ModernTextBox txtRol;
        private ModernLabel label4;
        private ModernLabel label3;
        private ModernLabel label6;
        private ModernComboBox cmbEstado;
        private ModernLabel label7;
    }
}
