using FarmaDesk.Desktop.UI;

namespace FarmaDesk.Desktop.Forms
{
    partial class UsuariosForm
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
            txtNombre = new ModernTextBox();
            label1 = new ModernLabel();
            textUsuario = new ModernTextBox();
            label2 = new ModernLabel();
            cmbRol = new ModernComboBox();
            label3 = new ModernLabel();
            cmbEstado = new ModernComboBox();
            label4 = new ModernLabel();
            txtClave = new ModernTextBox();
            label5 = new ModernLabel();
            dgvUsuarios = new ModernDataGridView();
            btnLimpiar = new ModernButton();
            btnGuardar = new ModernButton();
            btnNuevo = new ModernButton();
            btnEliminar = new ModernButton();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            SuspendLayout();
            
            txtNombre.Location = new Point(21, 31);
            txtNombre.Margin = new Padding(2);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(406, 30);
            txtNombre.TabIndex = 3;
            txtNombre.TextChanged += txtNombre_TextChanged;
            
            label1.AutoSize = true;
            label1.Location = new Point(21, 14);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(59, 15);
            label1.TabIndex = 2;
            label1.Text = "NOMBRE:";
             
            textUsuario.Location = new Point(443, 31);
            textUsuario.Margin = new Padding(2);
            textUsuario.Name = "textUsuario";
            textUsuario.Size = new Size(226, 30);
            textUsuario.TabIndex = 5;
            textUsuario.TextChanged += textUsuario_TextChanged;
           
            label2.AutoSize = true;
            label2.Location = new Point(443, 14);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(59, 15);
            label2.TabIndex = 4;
            label2.Text = "USUARIO:";
            
            cmbRol.FormattingEnabled = true;
            cmbRol.Location = new Point(21, 90);
            cmbRol.Margin = new Padding(2);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(192, 23);
            cmbRol.TabIndex = 7;
            cmbRol.SelectedIndexChanged += cmbRol_SelectedIndexChanged;
             
            label3.AutoSize = true;
            label3.Location = new Point(21, 74);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(32, 15);
            label3.TabIndex = 6;
            label3.Text = "ROL:";
            
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Location = new Point(233, 90);
            cmbEstado.Margin = new Padding(2);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(192, 23);
            cmbEstado.TabIndex = 9;
            cmbEstado.SelectedIndexChanged += cmbEstado_SelectedIndexChanged;
            
            label4.AutoSize = true;
            label4.Location = new Point(233, 74);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(53, 15);
            label4.TabIndex = 8;
            label4.Text = "ESTADO:";
             
            txtClave.Location = new Point(443, 91);
            txtClave.Margin = new Padding(2);
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(226, 30);
            txtClave.TabIndex = 11;
            txtClave.TextChanged += txtClave_TextChanged;
            
            label5.AutoSize = true;
            label5.Location = new Point(443, 74);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(44, 15);
            label5.TabIndex = 10;
            label5.Text = "CLAVE:";
             
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.Location = new Point(21, 176);
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.Size = new Size(887, 249);
            dgvUsuarios.TabIndex = 25;
            dgvUsuarios.Theme = GridTheme.TealClean;
            dgvUsuarios.CellContentClick += dgvUsuarios_CellContentClick;
             
            btnLimpiar.Location = new Point(844, 14);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 26);
            btnLimpiar.TabIndex = 23;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Variant = ButtonVariant.Secondary;
            btnLimpiar.Click += btnLimpiar_Click;
             
            btnGuardar.Location = new Point(833, 144);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 26);
            btnGuardar.TabIndex = 22;
            btnGuardar.Text = "Guardar";
            btnGuardar.Variant = ButtonVariant.Success;
            btnGuardar.Click += btnGuardar_Click;
            
            btnNuevo.Location = new Point(742, 144);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(75, 26);
            btnNuevo.TabIndex = 21;
            btnNuevo.Text = "Nuevo";
            btnNuevo.Variant = ButtonVariant.Primary;
            btnNuevo.Click += btnNuevo_Click;
            
            btnEliminar.Location = new Point(742, 14);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 26);
            btnEliminar.TabIndex = 30;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Variant = ButtonVariant.Danger;
            btnEliminar.Click += btnEliminar_Click;
             
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(931, 528);
            Controls.Add(btnEliminar);
            Controls.Add(dgvUsuarios);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(txtClave);
            Controls.Add(label5);
            Controls.Add(cmbEstado);
            Controls.Add(label4);
            Controls.Add(cmbRol);
            Controls.Add(label3);
            Controls.Add(textUsuario);
            Controls.Add(label2);
            Controls.Add(txtNombre);
            Controls.Add(label1);
            Name = "UsuariosForm";
            Text = "UsuariosForm";
            Load += UsuariosForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ModernTextBox txtNombre;
        private ModernLabel label1;
        private ModernTextBox textUsuario;
        private ModernLabel label2;
        private ModernComboBox cmbRol;
        private ModernLabel label3;
        private ModernComboBox cmbEstado;
        private ModernLabel label4;
        private ModernTextBox txtClave;
        private ModernLabel label5;
        private ModernDataGridView dgvUsuarios;
        private ModernButton btnLimpiar;
        private ModernButton btnGuardar;
        private ModernButton btnNuevo;
        private ModernButton btnEliminar;
    }
}
