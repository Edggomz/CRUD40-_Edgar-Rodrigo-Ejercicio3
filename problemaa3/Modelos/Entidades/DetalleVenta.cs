using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Modelos.Entidades
{
    public class DetalleVenta
        {
            private int id_Detalle_Venta;
            private int id_Venta;
            private int id_Producto;
            private int cantidad;
            private decimal precio_Unitario;

            public int Id_Detalle_Venta { get => id_Detalle_Venta; set => id_Detalle_Venta = value; }
            public int Id_Venta { get => id_Venta; set => id_Venta = value; }
            public int Id_Producto { get => id_Producto; set => id_Producto = value; }
            public int Cantidad { get => cantidad; set => cantidad = value; }
            public decimal Precio_Unitario { get => precio_Unitario; set => precio_Unitario = value; }
            public decimal Subtotal => Cantidad * precio_Unitario;

        public bool RegistrarDetalle()
            {
                try
                {
                    SqlConnection conn = Conexion.Conexion.conectar();
                    string query = "INSERT INTO detalle_venta (id_Venta, id_Producto, cantidad, precio_Unitario) " +
                                   "VALUES (@id_Venta, @id_Producto, @cantidad, @precio_Unitario)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id_Venta", id_Venta);
                    cmd.Parameters.AddWithValue("@id_Producto", id_Producto);
                    cmd.Parameters.AddWithValue("@cantidad", cantidad);
                    cmd.Parameters.AddWithValue("@precio_Unitario", precio_Unitario);
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al registrar detalle de venta: " + ex.Message);
                    return false;
                }
            }

            public static List<DetalleVenta> ObtenerPorVenta(int idVenta)
            {
                List<DetalleVenta> lista = new List<DetalleVenta>();
                using (SqlConnection conn = Conexion.Conexion.conectar())
                {
                    conn.Open();
                    string query = "SELECT * FROM detalle_venta WHERE id_Venta = @idVenta";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idVenta", idVenta);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        DetalleVenta detalle = new DetalleVenta();
                        detalle.Id_Detalle_Venta = Convert.ToInt32(reader["id_Detalle_Venta"]);
                        detalle.Id_Venta = Convert.ToInt32(reader["id_Venta"]);
                        detalle.Id_Producto = Convert.ToInt32(reader["id_Producto"]);
                        detalle.Cantidad = Convert.ToInt32(reader["cantidad"]);
                        detalle.Precio_Unitario = Convert.ToDecimal(reader["precio_Unitario"]);
                        lista.Add(detalle);
                    }
                }
                return lista;
            }

            public static DataTable CargarDetalles(int idVenta)
            {
                SqlConnection conn = Conexion.Conexion.conectar();
                string query = "SELECT p.nombre, dv.cantidad, dv.precio_Unitario " +
                               "FROM detalle_venta dv " +
                               "JOIN producto p ON dv.id_Producto = p.id_Producto " +
                               "WHERE dv.id_Venta = @idVenta";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@idVenta", idVenta);
                DataTable tabla = new DataTable();
                adapter.Fill(tabla);
                return tabla;
            }
            public static bool EliminarPorVenta(int idVenta)
            {
                try
                {
                    SqlConnection conn = Conexion.Conexion.conectar();
                    string query = "DELETE FROM detalle_venta WHERE id_Venta = @idVenta";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idVenta", idVenta);
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar detalles: " + ex.Message);
                    return false;
                }
            }
            public static decimal CalcularSubtotal(int idVenta)
            {
                decimal total = 0;
                using (SqlConnection conn = Conexion.Conexion.conectar())
                {
                    conn.Open();
                    string query = "SELECT SUM(cantidad * precio_Unitario) FROM detalle_venta WHERE id_Venta = @idVenta";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idVenta", idVenta);
                    object resultado = cmd.ExecuteScalar();
                    if (resultado != DBNull.Value)
                    {
                        total = Convert.ToDecimal(resultado);
                    }
                }
                return total;
            }
            public bool EditarDetalle()
            {
                try
                {
                    SqlConnection conn = Conexion.Conexion.conectar();
                    string query = "UPDATE detalle_venta SET cantidad = @cantidad, precio_Unitario = @precio_Unitario " +
                                   "WHERE id_Detalle_Venta = @idDetalle";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@cantidad", cantidad);
                    cmd.Parameters.AddWithValue("@precio_Unitario", precio_Unitario);
                    cmd.Parameters.AddWithValue("@idDetalle", id_Detalle_Venta);
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al editar detalle: " + ex.Message);
                    return false;
                }
            }
    }
}       
