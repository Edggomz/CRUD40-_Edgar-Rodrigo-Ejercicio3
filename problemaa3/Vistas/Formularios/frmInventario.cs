using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Modelos.Conexion;

namespace Vistas.Formularios
{
    public partial class frmInventario : Form
    {
        public frmInventario()
        {
            InitializeComponent();
        }

        private void frmInventario_Load(object sender, EventArgs e)
        {
            txtBuscar.MaxLength = 50;
            txtBuscar.KeyPress += ValidarBusquedaCaracteres;

            dgvInventario.AutoGenerateColumns = true;
            dgvInventario.ReadOnly = true;
            dgvInventario.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventario.MultiSelect = false;

            BuscarProductosInventario("");
        }

        private void BuscarProductosInventario(string filtro)
        {
            try
            {
                using (SqlConnection conn = Conexion.conectar())
                {
                    string query = "SELECT id_Producto, nombre, precio, unidad, descripcion " +
                                   "FROM producto " +
                                   "WHERE nombre LIKE @filtro OR descripcion LIKE @filtro";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@filtro", "%" + filtro + "%");

                    DataTable tabla = new DataTable();
                    adapter.Fill(tabla);
                    dgvInventario.DataSource = tabla;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar inventario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ValidarBusquedaCaracteres(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) &&
                e.KeyChar != ' ' && e.KeyChar != '-' && e.KeyChar != '_')
            {
                e.Handled = true;
            }
        }

        private void txtBuscar_TextChanged_1(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim();
            BuscarProductosInventario(filtro);
        }
    }
}