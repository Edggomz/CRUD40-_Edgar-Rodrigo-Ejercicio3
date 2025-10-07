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
    internal class MovimientoInventario
    {
        private int id_Movimiento;
        private int id_Producto;
        private string tipo_Movimiento;
        private int cantidad;
        private DateTime fecha;

        public int Id_Movimiento { get => id_Movimiento; set => id_Movimiento = value; }
        public int Id_Producto { get => id_Producto; set => id_Producto = value; }
        public string Tipo_Movimiento { get => tipo_Movimiento; set => tipo_Movimiento = value; }
        public int Cantidad { get => cantidad; set => cantidad = value; }
        public DateTime Fecha { get => fecha; set => fecha = value; }

        public bool RegistrarMovimiento()
        {
            try
            {
                SqlConnection conn = Conexion.Conexion.conectar();
                string query = "INSERT INTO movimiento_inventario (id_Producto, tipo_Movimiento, cantidad, fecha, observacion) " +
                               "VALUES (@id_Producto, @tipo, @cantidad, @fecha, @observacion)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id_Producto", id_Producto);
                cmd.Parameters.AddWithValue("@tipo", tipo_Movimiento);
                cmd.Parameters.AddWithValue("@cantidad", cantidad);
                cmd.Parameters.AddWithValue("@fecha", fecha);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar movimiento: " + ex.Message);
                return false;
            }
        }
        public static List<MovimientoInventario> ConsultarTodos()
        {
            List<MovimientoInventario> lista = new List<MovimientoInventario>();
            using (SqlConnection conn = Conexion.Conexion.conectar())
            {
                conn.Open();
                string query = "SELECT * FROM movimiento_inventario";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    MovimientoInventario m = new MovimientoInventario();
                    m.Id_Movimiento = Convert.ToInt32(reader["id_Movimiento"]);
                    m.Id_Producto = Convert.ToInt32(reader["id_Producto"]);
                    m.Tipo_Movimiento = reader["tipo_Movimiento"].ToString();
                    m.Cantidad = Convert.ToInt32(reader["cantidad"]);
                    m.Fecha = Convert.ToDateTime(reader["fecha"]);
                    lista.Add(m);
                }
            }
            return lista;
        }

        public static DataTable CargarMovimientos()
        {
            SqlConnection conn = Conexion.Conexion.conectar();
            string query = "SELECT m.id_Movimiento, p.nombre, m.tipo_Movimiento, m.cantidad, m.fecha, m.observacion " +
                           "FROM movimiento_inventario m " +
                           "JOIN producto p ON m.id_Producto = p.id_Producto";
            SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);
            return tabla;
        }

        public bool EliminarMovimiento()
        {
            try
            {
                SqlConnection conn = Conexion.Conexion.conectar();
                string query = "DELETE FROM movimiento_inventario WHERE id_Movimiento = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id_Movimiento);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar movimiento: " + ex.Message);
                return false;
            }
        }

        public bool EditarMovimiento()
        {
            try
            {
                SqlConnection conn = Conexion.Conexion.conectar();
                string query = "UPDATE movimiento_inventario SET id_Producto = @id_Producto, tipo_Movimiento = @tipo, " +
                               "cantidad = @cantidad, fecha = @fecha, observacion = @observacion WHERE id_Movimiento = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id_Producto", id_Producto);
                cmd.Parameters.AddWithValue("@tipo", tipo_Movimiento);
                cmd.Parameters.AddWithValue("@cantidad", cantidad);
                cmd.Parameters.AddWithValue("@fecha", fecha);
                cmd.Parameters.AddWithValue("@id", id_Movimiento);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar movimiento: " + ex.Message);
                return false;
            }
        }
        public static List<MovimientoInventario> ConsultarPorTipo(string tipo)
        {
            List<MovimientoInventario> lista = new List<MovimientoInventario>();
            SqlConnection conn = Conexion.Conexion.conectar();
            string query = "SELECT * FROM movimiento_inventario WHERE tipo_Movimiento = @tipo";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@tipo", tipo);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                MovimientoInventario m = new MovimientoInventario();
                m.Id_Movimiento = Convert.ToInt32(reader["id_Movimiento"]);
                m.Id_Producto = Convert.ToInt32(reader["id_Producto"]);
                m.Tipo_Movimiento = reader["tipo_Movimiento"].ToString();
                m.Cantidad = Convert.ToInt32(reader["cantidad"]);
                lista.Add(m);
            }
            return lista;
        }

    }
}
