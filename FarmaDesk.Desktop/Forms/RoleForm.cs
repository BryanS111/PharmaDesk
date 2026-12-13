using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FarmaDesk.BusinessLogic;
using FarmaDesk.Entity;

namespace FarmaDesk.Desktop.Forms
{
    public partial class RoleForm : Form
    {
        private readonly RoleRepository _services;
        private readonly EstadoRepository _servicesEstado;
        List<Role> _listRoles;
        private int _idSeleccionado = 0;

        public RoleForm(RoleRepository repo, EstadoRepository repoEstado)
        {
            InitializeComponent();
            Load -= RoleForm_Load;
            Load += RoleForm_Load;
            _services = repo;
            _servicesEstado = repoEstado;

            dataGrid_Rol.CellClick -= dataGrid_Rol_CellContentClick;
            dataGrid_Rol.CellContentClick -= dataGrid_Rol_CellContentClick;
            dataGrid_Rol.CellContentClick += dataGrid_Rol_CellContentClick;
        }

        private static string MensajeReal(Exception ex)
        {
            Exception inner = ex;
            while (inner.InnerException != null) inner = inner.InnerException;
            return inner.Message;
        }

        private void RoleForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadStates();
                UpdateGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show(MensajeReal(ex), "Error al cargar roles",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadStates()
        {
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.DataSource = _servicesEstado.GetAll()
                .Where(s => s.ID_Estado == EstadoIds.Activo || s.ID_Estado == EstadoIds.Inactivo)
                .ToList();
            cmbEstado.DisplayMember = "Estado";
            cmbEstado.ValueMember = "ID_Estado";
            cmbEstado.SelectedValue = EstadoIds.Activo;
        }

        private void UpdateGrid()
        {
            _listRoles = _services.GetAll();

            var query = (from x in _listRoles
                         select new
                         {
                             Id = x.ID_Rol,
                             Rol = x.Rol,
                             Descripcion = x.Descripcion,
                             Estado = x.Estado?.Estado ?? string.Empty
                         }).ToList();

            dataGrid_Rol.DataSource = query;
            AgregarIconos();
        }

        private void AgregarIconos()
        {
            if (dataGrid_Rol.Columns.Contains("colEditar")) return;

            var colEditar = new DataGridViewImageColumn();
            colEditar.Name = "colEditar";
            colEditar.HeaderText = "";
            colEditar.Image = Properties.Resources.editar;
            dataGrid_Rol.Columns.Add(colEditar);

            var colEliminar = new DataGridViewImageColumn();
            colEliminar.Name = "colEliminar";
            colEliminar.HeaderText = "";
            colEliminar.Image = Properties.Resources.eliminar;
            dataGrid_Rol.Columns.Add(colEliminar);
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            _idSeleccionado = 0;
            txtRol.Clear();
            textDescripcion.Clear();
            cmbEstado.SelectedValue = EstadoIds.Activo;
            dataGrid_Rol.ClearSelection();
            txtRol.Focus();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            _idSeleccionado = 0;
            txtRol.Clear();
            textDescripcion.Clear();
            cmbEstado.SelectedValue = EstadoIds.Activo;
            txtRol.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtRol.Text))
                {
                    MessageBox.Show("El nombre del rol es obligatorio.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtRol.Focus();
                    return;
                }

                if (cmbEstado.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un estado.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idEstado = Convert.ToInt32(cmbEstado.SelectedValue);

                if (_idSeleccionado == 0)
                {
                    var rol = new Role
                    {
                        Rol = txtRol.Text.Trim(),
                        Descripcion = string.IsNullOrWhiteSpace(textDescripcion.Text) ? null : textDescripcion.Text.Trim(),
                        ID_Estado = idEstado
                    };

                    _services.Insert(rol);
                    MessageBox.Show("Rol guardado correctamente.");
                }
                else
                {
                    var rol = _services.GetById(_idSeleccionado);
                    if (rol == null)
                    {
                        MessageBox.Show("Rol no encontrado.");
                        return;
                    }

                    rol.Rol = txtRol.Text.Trim();
                    rol.Descripcion = string.IsNullOrWhiteSpace(textDescripcion.Text) ? null : textDescripcion.Text.Trim();
                    rol.ID_Estado = idEstado;

                    _services.Update(rol);
                    MessageBox.Show("Rol actualizado correctamente.");
                }

                UpdateGrid();
                btnLimpiar_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(MensajeReal(ex), "No se pudo guardar el rol",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un rol de la tabla.");
                return;
            }

            var respuesta = MessageBox.Show(
                "¿Desea desactivar este rol?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes) return;

            try
            {
                _services.Deactivate(_idSeleccionado);
                MessageBox.Show("Rol desactivado correctamente.");

                UpdateGrid();
                btnLimpiar_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show(MensajeReal(ex), "No se pudo desactivar el rol",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGrid_Rol_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var columnName = dataGrid_Rol.Columns[e.ColumnIndex].Name;
            if (columnName != "colEditar" && columnName != "colEliminar") return;

            var fila = dataGrid_Rol.Rows[e.RowIndex];
            _idSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);

            var rol = _services.GetById(_idSeleccionado);
            if (rol == null) return;

            if (columnName == "colEditar")
            {
                txtRol.Text = rol.Rol;
                textDescripcion.Text = rol.Descripcion ?? "";
                cmbEstado.SelectedValue = rol.ID_Estado;
                return;
            }

            btnEliminar_Click(sender, e);
        }

        private void txtRol_TextChanged(object sender, EventArgs e)
        {

        }

        private void textDescripcion_TextChanged(object sender, EventArgs e)
        {

        }

        private void RoleForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
