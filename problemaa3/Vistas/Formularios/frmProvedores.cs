using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Modelos.Conexion;
using Modelos.Entidades;

namespace Vistas.Formularios
{
    public partial class frmProvedores : Form
    {
        public frmProvedores()
        {
            InitializeComponent();
        }
        private void frmProvedores_Load(object sender, EventArgs e)
        {
            CargarProveedores();
            txtnombre_Proveedor.KeyPress += txtnombre_Proveedor_KeyPress;
            txtNombreActualizar.KeyPress += txtNombreActualizar_KeyPress;
            txtNumeroActualizar.KeyPress += ValidarNumeroTelefono;
            txtNumeroProveedor.KeyPress += ValidarNumeroTelefono;

        }
        private void txtnombre_Proveedor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }
        private void txtNombreActualizar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }
        private void ValidarNumeroTelefono(object sender, KeyPressEventArgs e)
        {
            var txt = sender as System.Windows.Forms.TextBox;
            if (txt == null) return;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
                return;
            }
            if (e.KeyChar == '-' && txt.Text.Contains('-'))
            {
                e.Handled = true;
                return;
            }
            if (txt.Text.Length >= 9 && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private bool ValidarProveedor(string nombre, string correo, string telefono, string direccion, ErrorProvider ep, TextBox txtNombre, TextBox txtCorreo, TextBox txtTelefono, TextBox txtDireccion)
        {
            bool valido = true;
            ep.Clear();

            if (string.IsNullOrWhiteSpace(nombre) || nombre.Length > 100 || !Regex.IsMatch(nombre, @"^[\p{L}\s]+$"))
            {
                ep.SetError(txtNombre, "Nombre inválido (solo letras y espacios, máx. 100)");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(correo) || correo.Length > 100 || !Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                ep.SetError(txtCorreo, "Correo inválido");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(telefono) || !Regex.IsMatch(telefono, @"^(\d{8}|\d{4}-\d{4})$"))
            {
                ep.SetError(txtTelefono, "Teléfono inválido (usa 12345678 o 1234-5678)");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(direccion) || direccion.Length > 200)
            {
                ep.SetError(txtDireccion, "Dirección inválida (máx. 200)");
                valido = false;
            }

            return valido;
        }
        private void CargarProveedores()
        {
            dgvProveedoresAgregar.DataSource = Proveedor.CargarProveedores();
            dgvProveedoresActualizar.DataSource = Proveedor.CargarProveedores();
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string nombre = txtnombre_Proveedor.Text.Trim();
            string correo = txtEmailProvedor.Text.Trim();
            string telefono = txtNumeroProveedor.Text.Trim();
            string direccion = txtDireccionProveedor.Text.Trim();

            if (!ValidarProveedor(nombre, correo, telefono, direccion, errorProvider1, txtnombre_Proveedor, txtEmailProvedor, txtNumeroProveedor, txtDireccionProveedor))
                return;

            Proveedor nuevo = new Proveedor
            {
                Nombre_Proveedor = nombre,
                Correo = correo,
                Telefono = telefono,
                Direccion = direccion
            };

            if (nuevo.RegistrarProveedor())
            {
                MessageBox.Show("Proveedor agregado correctamente");
                LimpiarCamposAgregar();
                CargarProveedores();
            }
        }
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvProveedoresActualizar.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un proveedor para actualizar");
                return;
            }

            string nombre = txtNombreActualizar.Text.Trim();
            string correo = txtEmailActualizar.Text.Trim();
            string telefono = txtNumeroActualizar.Text.Trim();
            string direccion = txtDireccionActualizar.Text.Trim();

            if (!ValidarProveedor(nombre, correo, telefono, direccion, errorProvider1, txtNombreActualizar, txtEmailActualizar, txtNumeroActualizar, txtDireccionActualizar))
                return;

            int id = Convert.ToInt32(dgvProveedoresActualizar.CurrentRow.Cells["id_Proveedor"].Value);

            Proveedor proveedor = new Proveedor
            {
                Id_Proveedor = id,
                Nombre_Proveedor = nombre,
                Correo = correo,
                Telefono = telefono,
                Direccion = direccion
            };

            if (proveedor.EditarProveedor())
            {
                MessageBox.Show("Proveedor actualizado correctamente");

                LimpiarCamposActualizar();
                dgvProveedoresActualizar.DataSource = null;
                dgvProveedoresActualizar.Rows.Clear();
                CargarProveedores();
                dgvProveedoresActualizar.Sort(dgvProveedoresActualizar.Columns["id_Proveedor"], ListSortDirection.Ascending);
            }
            else
            {
                MessageBox.Show("No se pudo actualizar el proveedor. Verifique los datos.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProveedoresAgregar.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un proveedor para eliminar");
                return;
            }

            DialogResult result = MessageBox.Show("¿Eliminar proveedor?", "Confirmación", MessageBoxButtons.YesNo);
            if (result != DialogResult.Yes) return;

            int id = Convert.ToInt32(dgvProveedoresAgregar.CurrentRow.Cells["id_Proveedor"].Value);

            Proveedor proveedor = new Proveedor { Id_Proveedor = id };

            if (proveedor.EliminarProveedor())
            {
                MessageBox.Show("Proveedor eliminado correctamente");
                CargarProveedores();
            }
        }
        private void txtBuscar1_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscar1.Text.Trim();

            if (string.IsNullOrEmpty(filtro))
            {
                dgvProveedoresAgregar.DataSource = Proveedor.CargarProveedores();
            }
            else
            {
                dgvProveedoresAgregar.DataSource = Proveedor.BuscarProveedor(filtro);
            }
        }
        private void LimpiarCamposAgregar()
        {
            txtnombre_Proveedor.Clear();
            txtEmailProvedor.Clear();
            txtNumeroProveedor.Clear();
            txtDireccionProveedor.Clear();
        }

        private void LimpiarCamposActualizar()
        {
            txtNombreActualizar.Clear();
            txtEmailActualizar.Clear();
            txtNumeroActualizar.Clear();
            txtDireccionActualizar.Clear();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(filtro))
            {
                dgvProveedoresActualizar.DataSource = Proveedor.CargarProveedores();
            }
            else
            {
                dgvProveedoresActualizar.DataSource = Proveedor.BuscarProveedor(filtro);
            }
        }

        private void dgvProveedoresAgregar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvProveedoresAgregar.Rows[e.RowIndex];

                txtNombreActualizar.Text = fila.Cells["nombre_Proveedor"].Value.ToString();
                txtEmailActualizar.Text = fila.Cells["correo"].Value.ToString();
                txtNumeroActualizar.Text = fila.Cells["telefono"].Value.ToString();
                txtDireccionActualizar.Text = fila.Cells["direccion"].Value.ToString();
            }
        }

        private void dgvProveedoresActualizar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvProveedoresActualizar.Rows[e.RowIndex];

                txtNombreActualizar.Text = fila.Cells["nombre_Proveedor"].Value?.ToString() ?? "";
                txtEmailActualizar.Text = fila.Cells["correo"].Value?.ToString() ?? "";
                txtNumeroActualizar.Text = fila.Cells["telefono"].Value?.ToString() ?? "";
                txtDireccionActualizar.Text = fila.Cells["direccion"].Value?.ToString() ?? "";
                dgvProveedoresActualizar.Tag = fila.Cells["id_Proveedor"].Value;
            }
        }

        private void txtnombre_Proveedor_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNumeroProveedor_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
