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
    public partial class frmVentas : Form
    {
        private List<DetalleVenta> carrito = new List<DetalleVenta>();
        private decimal totalVenta = 0;


        public frmVentas()
        {
            InitializeComponent();
            txtCantidad.MaxLength = 25;
            txtCantidad.KeyPress += txtCantidad_KeyPress;




        }

        private void frmVentas_Load(object sender, EventArgs e)
        {
            CargarProductos();

            cbUsuario.Visible = false;
            cbUsuario.Enabled = false;
            lblUsuario.Visible = false;
            lblUsuario.Enabled = false;


            txtTotal.ReadOnly = true;
            txtPrecioUnitario.ReadOnly = true;

            dgvCarrito.Columns.Add("Producto", "Producto");
            dgvCarrito.Columns.Add("Cantidad", "Cantidad");
            dgvCarrito.Columns.Add("Precio", "Precio Unitario");
            dgvCarrito.Columns.Add("Subtotal", "Subtotal");
        }

        private void CargarProductos()
        {
            try
            {
                using (SqlConnection conn = Conexion.conectar())
                {
                    string query = "SELECT id_Producto, nombre, precio FROM producto WHERE estado = 1";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable tabla = new DataTable();
                    adapter.Fill(tabla);

                    cbProducto.DataSource = tabla;
                    cbProducto.DisplayMember = "nombre";
                    cbProducto.ValueMember = "id_Producto";
                    cbProducto.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message);
            }
        }

        private void cbProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbProducto.SelectedIndex != -1)
            {
                DataRowView producto = (DataRowView)cbProducto.SelectedItem;
                txtPrecioUnitario.Text = producto["precio"].ToString();
            }
        }


        private void bntAgregarProducto_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool valido = true;

            if (cbProducto.SelectedIndex == -1)
            {
                errorProvider1.SetError(cbProducto, "Seleccione un producto");
                valido = false;
            }

            if (!Regex.IsMatch(txtCantidad.Text.Trim(), @"^\d+$") || Convert.ToInt32(txtCantidad.Text) <= 0)
            {
                errorProvider1.SetError(txtCantidad, "Cantidad inválida");
                valido = false;
            }

            if (!decimal.TryParse(txtPrecioUnitario.Text.Trim(), out decimal precio) || precio <= 0)
            {
                errorProvider1.SetError(txtPrecioUnitario, "Precio inválido");
                valido = false;
            }

            if (!valido) return;

            int cantidad = Convert.ToInt32(txtCantidad.Text.Trim());
            int idProducto = Convert.ToInt32(cbProducto.SelectedValue);

            var existente = carrito.FirstOrDefault(p => p.Id_Producto == idProducto);
            if (existente != null)
            {
                existente.Cantidad += cantidad;
            }
            else
            {
                carrito.Add(new DetalleVenta
                {
                    Id_Producto = idProducto,
                    Cantidad = cantidad,
                    Precio_Unitario = precio
                });

            }

            ActualizarCarrito();
            LimpiarProducto();
        }

        private void ActualizarCarrito()
        {
            dgvCarrito.Rows.Clear();
            totalVenta = 0;

            foreach (var item in carrito)
            {
                string nombre = ObtenerNombreProducto(item.Id_Producto);
                decimal subtotal = item.Subtotal;
                totalVenta += subtotal;

                dgvCarrito.Rows.Add(nombre, item.Cantidad, item.Precio_Unitario.ToString("F2"), subtotal.ToString("F2"));
            }

            txtTotal.Text = totalVenta.ToString("F2");
        }
        private void LimpiarProducto()
        {
            cbProducto.SelectedIndex = -1;
            txtPrecioUnitario.Clear();
            txtCantidad.Clear();
        }

        private string ObtenerNombreProducto(int idProducto)
        {
            using (SqlConnection conn = Conexion.conectar())
            {
                string query = "SELECT nombre FROM producto WHERE id_Producto = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", idProducto);
                conn.Open();
                return cmd.ExecuteScalar()?.ToString() ?? "Desconocido";
            }
        }


        private void btnRegistrarVenta_Click(object sender, EventArgs e)
        {
            if (carrito.Count == 0)
            {
                MessageBox.Show("Agregue al menos un producto al carrito", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Venta venta = new Venta
            {
                Id_Usuario = Sesion.IdUsuarioActivo,
                Total = totalVenta
            };

            if (venta.RegistrarVentas(carrito))
            {
                MessageBox.Show("Venta registrada correctamente");
                carrito.Clear();
                dgvCarrito.Rows.Clear();
                txtPrecioUnitario.Text = "0.00";
                LimpiarProducto();
            }
            else
            {
                MessageBox.Show("Error al registrar la venta");
            }
        }

        

        private void txtTotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTotal_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void txtPrecioUnitario_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTotal_TextChanged_2(object sender, EventArgs e)
        {

        }

        private void cbUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtCantidad.Text.Length >= 25 && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtCantidad_TextChanged(object sender, EventArgs e)
        {

        }
    }
}