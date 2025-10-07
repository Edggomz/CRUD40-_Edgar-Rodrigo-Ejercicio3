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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Vistas.Formularios
{
    public partial class frmProductos : Form
    {
        private Usuario usuarioActual;

        public frmProductos(Usuario usuario)
        {
            InitializeComponent();
            usuarioActual = usuario;
        }

        private void frmProductos_Load(object sender, EventArgs e)
        {
            if (!Sesion.EsAdministrador() && !Sesion.EsAlmacenista())
            {
                btnInsertar.Enabled = false;
                btnEliminar.Enabled = false;
                btnActualizar.Enabled = false;

                txtnombre.ReadOnly = true;
                txtPrecio.ReadOnly = true;
                txtDescripcion.ReadOnly = true;
            }
            CargarProveedores();
            CargarProductos();
            cbProveedor.DropDownStyle = ComboBoxStyle.DropDownList;
            cbProveedorActualizar.DropDownStyle = ComboBoxStyle.DropDownList;
            txtnombre.MaxLength = 50;
            txtUnidad.MaxLength = 30;
            txtDescripcion.MaxLength = 200;
            txtnombreActualizar.MaxLength = 50;
            txtDescripcionActualizar.MaxLength = 200;
            txtPrecio.KeyPress += SoloNumerosConDecimal;
            txtPrecioActualizar.KeyPress += SoloNumerosConDecimal;
            txtnombre.KeyPress += SoloLetrasEspacios;
            txtnombreActualizar.KeyPress += SoloLetrasEspacios;
            txtUnidad.KeyPress += SoloLetrasNumerosEspacios;
            dgvProductos.CellClick -= dgvProductos_CellClick;
            dgvProductos.CellClick += dgvProductos_CellClick;
            dgvProductos.CellContentClick -= dgvProductos_CellContentClick;
            dgvProductos.CellContentClick += dgvProductos_CellContentClick;

            dgvProductosActualizar.CellClick -= dgvProductosActualizar_CellClick;
            dgvProductosActualizar.CellClick += dgvProductosActualizar_CellClick;
            dgvProductosActualizar.CellContentClick -= dgvProductosActualizar_CellContentClick;
            dgvProductosActualizar.CellContentClick += dgvProductosActualizar_CellContentClick;
        }

        // ------------------- VALIDACIONES ---------------------
        private void SoloNumerosConDecimal(object sender, KeyPressEventArgs e)
        {
            var txt = sender as System.Windows.Forms.TextBox;
            if (txt == null) return;

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
                return;
            }

            if (e.KeyChar == '.' && txt.Text.Contains('.'))
            {
                e.Handled = true;
            }
        }

        private void SoloLetrasEspacios(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }

        private void SoloLetrasNumerosEspacios(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }
        private bool ValidarCampos(System.Windows.Forms.TextBox nombre,
                                   System.Windows.Forms.TextBox precio,
                                   System.Windows.Forms.TextBox unidad,
                                   System.Windows.Forms.TextBox descripcion,
                                   System.Windows.Forms.ComboBox proveedor)
        {
            errorProvider1.Clear();
            bool valido = true;

            string regexNombre = @"^[a-zA-ZÀ-ÿ\u00f1\u00d1\s]{1,100}$";
            string regexUnidad = @"^[a-zA-Z0-9\s]{1,20}$";
            string regexDescripcion = @"^[a-zA-Z0-9\s.,;:()¡!¿?\""-]{1,200}$";

            if (!Regex.IsMatch(nombre.Text.Trim(), regexNombre))
            {
                errorProvider1.SetError(nombre, "Nombre inválido (solo letras y espacios, máx. 100)");
                valido = false;
            }

            if (!decimal.TryParse(precio.Text.Trim(), out decimal precioVal) || precioVal <= 0)
            {
                errorProvider1.SetError(precio, "Precio inválido");
                valido = false;
            }

            if (!Regex.IsMatch(unidad.Text.Trim(), regexUnidad))
            {
                errorProvider1.SetError(unidad, "Unidad inválida");
                valido = false;
            }

            if (!Regex.IsMatch(descripcion.Text.Trim(), regexDescripcion))
            {
                errorProvider1.SetError(descripcion, "Descripción inválida");
                valido = false;
            }

            if (proveedor.SelectedIndex == -1)
            {
                errorProvider1.SetError(proveedor, "Seleccione un proveedor");
                valido = false;
            }

            return valido;
        }

        // ------------------- CRUD ---------------------
        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos(txtnombre, txtPrecio, txtUnidad, txtDescripcion, cbProveedor))
                return;

            Producto producto = new Producto
            {
                Nombre = txtnombre.Text.Trim(),
                Precio = decimal.Parse(txtPrecio.Text.Trim()),
                Unidad = txtUnidad.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Id_Proveedor = Convert.ToInt32(cbProveedor.SelectedValue),
                Estado = true
            };

            if (producto.RegistrarProducto())
            {
                MessageBox.Show("Producto insertado correctamente");
                LimpiarCampos();
                CargarProductos();
            }
            else
            {
                MessageBox.Show("Error al insertar producto");
            }
        }

        private void btnActualizar_Click_1(object sender, EventArgs e)
        {
            if (dgvProductosActualizar.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto para actualizar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidarCampos(txtnombreActualizar, txtPrecioActualizar, txtPiezasActualizar, txtDescripcionActualizar, cbProveedorActualizar))
                return;

            int id = Convert.ToInt32(dgvProductosActualizar.CurrentRow.Cells["id_Producto"].Value);

            Producto producto = new Producto
            {
                Id_Producto = id,
                Nombre = txtnombreActualizar.Text.Trim(),
                Precio = decimal.Parse(txtPrecioActualizar.Text.Trim()),
                Unidad = txtPiezasActualizar.Text.Trim(),
                Descripcion = txtDescripcionActualizar.Text.Trim(),
                Id_Proveedor = Convert.ToInt32(cbProveedorActualizar.SelectedValue),
                Estado = true
            };

            if (producto.EditarProducto())
            {
                MessageBox.Show("Producto actualizado correctamente");
                CargarProductos();
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("Error al actualizar producto");
            }
        }
        private void btnActualizar_Click(object sender, EventArgs e)
        {
           
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductosActualizar.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto para eliminar", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("¿Seguro que desea eliminar este producto?",
                "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                int id = Convert.ToInt32(dgvProductosActualizar.CurrentRow.Cells["id_Producto"].Value);
                Producto producto = new Producto { Id_Producto = id };

                if (producto.EliminarProducto())
                {
                    MessageBox.Show("Producto eliminado correctamente");
                    CargarProductos();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show("Error al eliminar producto");
                }
            }
        }

        // ------------------- FUNCIONES AUXILIARES ---------------------
        private void CargarProductos()
        {
            try
            {
                DataTable tabla = Producto.CargarProductos();
                dgvProductos.DataSource = tabla;
                dgvProductosActualizar.DataSource = tabla.Copy();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message);
            }
        }

        private void CargarProveedores()
        {
            try
            {
                using (SqlConnection conn = Conexion.conectar())
                {
                    string query = "SELECT id_Proveedor, nombre_Proveedor FROM proveedor";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable tabla = new DataTable();
                    adapter.Fill(tabla);

                    cbProveedor.DataSource = tabla;
                    cbProveedor.DisplayMember = "nombre_Proveedor";
                    cbProveedor.ValueMember = "id_Proveedor";
                    cbProveedor.SelectedIndex = -1;

                    cbProveedorActualizar.DataSource = tabla.Copy();
                    cbProveedorActualizar.DisplayMember = "nombre_Proveedor";
                    cbProveedorActualizar.ValueMember = "id_Proveedor";
                    cbProveedorActualizar.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar proveedores: " + ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            txtnombre.Clear();
            txtPrecio.Clear();
            txtUnidad.Clear();
            txtDescripcion.Clear();
            txtnombreActualizar.Clear();
            txtPrecioActualizar.Clear();
            txtDescripcionActualizar.Clear();
            txtPiezasActualizar.Clear();
            cbProveedor.SelectedIndex = -1;
            cbProveedorActualizar.SelectedIndex = -1;
            errorProvider1.Clear();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            dgvProductosActualizar.DataSource = Producto.BuscarProducto(txtBuscar.Text.Trim());
        }

        private void txtBuscar1_TextChanged(object sender, EventArgs e)
        {
            dgvProductos.DataSource = Producto.BuscarProducto(txtBuscar1.Text.Trim());
        }
        private void dgvProductosActualizar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            RellenarCamposDesdeGrid(dgvProductosActualizar, e.RowIndex, txtnombreActualizar, txtPrecioActualizar, txtPiezasActualizar, txtDescripcionActualizar, cbProveedorActualizar);
        }

        private void dgvProductosActualizar_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvProductosActualizar_CellClick(sender, e);
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            RellenarCamposDesdeGrid(dgvProductos, e.RowIndex, txtnombre, txtPrecio, txtUnidad, txtDescripcion, cbProveedor);
        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvProductos_CellClick(sender, e);
        }
        private void RellenarCamposDesdeGrid(DataGridView grid, int rowIndex,
                                             System.Windows.Forms.TextBox nombre,
                                             System.Windows.Forms.TextBox precio,
                                             System.Windows.Forms.TextBox unidad,
                                             System.Windows.Forms.TextBox descripcion,
                                             System.Windows.Forms.ComboBox proveedor)
        {
            if (rowIndex < 0) return;
            DataGridViewRow fila = grid.Rows[rowIndex];
            nombre.Text = fila.Cells["nombre"].Value?.ToString() ?? "";
            precio.Text = fila.Cells["precio"].Value?.ToString() ?? "";
            unidad.Text = fila.Cells["unidad"].Value?.ToString() ?? "";
            descripcion.Text = fila.Cells["descripcion"].Value?.ToString() ?? "";
            proveedor.Text = fila.Cells["nombre"].Value?.ToString() ?? "";
        }


    }

}
