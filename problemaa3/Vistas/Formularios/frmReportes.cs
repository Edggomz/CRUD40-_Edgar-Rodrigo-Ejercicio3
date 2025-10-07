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
    public partial class frmReportes : Form
    {
        public frmReportes()
        {
            InitializeComponent();
        }
        private void frmReportes_Load(object sender, EventArgs e)
        {
            cbReportes.Items.Add("Últimos productos agregados");
            cbReportes.Items.Add("Últimos productos vendidos");
            cbReportes.Items.Add("Últimos 5 usuario registrado");
            cbReportes.Items.Add("Usuario con más ventas");
            cbReportes.Items.Add("Producto más vendido");
            cbReportes.Items.Add("Productos sin ventas");
            cbReportes.Items.Add("Productos con menos de 5 ventas");


            cbReportes.SelectedIndex = 0;
        }

        private void dgvReportes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cbReportes_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string seleccion = cbReportes.SelectedItem.ToString();
            string query = "";

            switch (seleccion)
            {
                case "Últimos productos agregados":
                    query = "SELECT TOP 10 nombre, precio FROM producto ORDER BY id_Producto DESC";
                    break;

                case "Últimos productos vendidos":
                    query = @"SELECT TOP 10 p.nombre AS Producto, dv.cantidad, v.id_Venta AS NroVenta
                  FROM detalle_venta dv
                  INNER JOIN producto p ON dv.id_Producto = p.id_Producto
                  INNER JOIN venta v ON dv.id_Venta = v.id_Venta
                  ORDER BY v.id_Venta DESC";
                    break;

                case "Últimos 5 usuario registrado":
                    query = "SELECT TOP 5 nombre_Usuario FROM usuario ORDER BY id_Usuario DESC";
                    break;

                case "Usuario con más ventas":
                    query = @"SELECT u.nombre_Usuario, COUNT(v.id_Venta) AS TotalVentas
                  FROM venta v
                  INNER JOIN usuario u ON v.id_Usuario = u.id_Usuario
                  GROUP BY u.nombre_Usuario
                  ORDER BY TotalVentas DESC";
                    break;

                case "Producto más vendido":
                    query = @"SELECT TOP 1 p.nombre AS Producto, SUM(dv.cantidad) AS TotalVendido
                  FROM detalle_venta dv
                  INNER JOIN producto p ON dv.id_Producto = p.id_Producto
                  GROUP BY p.nombre
                  ORDER BY TotalVendido DESC";
                    break;

                case "Productos sin ventas":
                    query = @"SELECT p.id_Producto, p.nombre, p.precio
                  FROM producto p
                  WHERE p.id_Producto NOT IN (
                      SELECT DISTINCT dv.id_Producto FROM detalle_venta dv
                  )
                  ORDER BY p.id_Producto";
                    break;

                case "Productos con menos de 5 ventas":
                    query = @"SELECT p.id_Producto, p.nombre, SUM(dv.cantidad) AS TotalVendido
                  FROM detalle_venta dv
                  INNER JOIN producto p ON dv.id_Producto = p.id_Producto
                  GROUP BY p.id_Producto, p.nombre
                  HAVING SUM(dv.cantidad) < 5
                  ORDER BY TotalVendido ASC";
                    break;
            }

            if (!string.IsNullOrEmpty(query))
            {
                try
                {
                    using (SqlConnection conn = Conexion.conectar())
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                        DataTable tabla = new DataTable();
                        adapter.Fill(tabla);
                        dgvReportes.DataSource = tabla;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar reporte: " + ex.Message);
                }
            }
        }
    }
}
