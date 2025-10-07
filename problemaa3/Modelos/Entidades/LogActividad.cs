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
    internal class LogActividad
    {
            private int id_Log;
            private int id_Usuario;
            private string accion;
            private DateTime fecha;

            public int Id_Log { get => id_Log; set => id_Log = value; }
            public int Id_Usuario { get => id_Usuario; set => id_Usuario = value; }
            public string Accion { get => accion; set => accion = value; }
            public DateTime Fecha { get => fecha; set => fecha = value; }

            public bool RegistrarLog()
            {
                try
                {
                    SqlConnection conn = Conexion.Conexion.conectar();
                    string query = "INSERT INTO log_actividad (id_Usuario, accion, fecha) VALUES (@id_Usuario, @accion, @fecha)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id_Usuario", id_Usuario);
                    cmd.Parameters.AddWithValue("@accion", accion);
                    cmd.Parameters.AddWithValue("@fecha", fecha);
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al registrar actividad: " + ex.Message);
                    return false;
                }
            }
            public static List<LogActividad> ConsultarTodos()
            {
                List<LogActividad> lista = new List<LogActividad>();
                using (SqlConnection conn = Conexion.Conexion.conectar())
                {
                    conn.Open();
                    string query = "SELECT * FROM log_actividad";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        LogActividad log = new LogActividad();
                        log.Id_Log = Convert.ToInt32(reader["id_Log"]);
                        log.Id_Usuario = Convert.ToInt32(reader["id_Usuario"]);
                        log.Accion = reader["accion"].ToString();
                        log.Fecha = Convert.ToDateTime(reader["fecha"]);
                        lista.Add(log);
                    }
                }
                return lista;
            }
            public static DataTable CargarLogs()
            {
                SqlConnection conn = Conexion.Conexion.conectar();
                string query = "SELECT l.id_Log, u.nombre_Usuario, l.accion, l.fecha " +
                               "FROM log_actividad l " +
                               "JOIN usuario u ON l.id_Usuario = u.id_Usuario";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable tabla = new DataTable();
                adapter.Fill(tabla);
                return tabla;
            }
            public bool EliminarLog()
            {
                try
                {
                    SqlConnection conn = Conexion.Conexion.conectar();
                    string query = "DELETE FROM log_actividad WHERE id_Log = @id_Log";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id_Log", id_Log);
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar log: " + ex.Message);
                    return false;
                }
            }
            public bool EditarLog()
            {
                try
                {
                    SqlConnection conn = Conexion.Conexion.conectar();
                    string query = "UPDATE log_actividad SET accion = @accion, fecha = @fecha WHERE id_Log = @id_Log";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@accion", accion);
                    cmd.Parameters.AddWithValue("@fecha", fecha);
                    cmd.Parameters.AddWithValue("@id_Log", id_Log);
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al editar log: " + ex.Message);
                    return false;
                }
            }
            public static List<LogActividad> ConsultarPorUsuario(int idUsuario)
            {
                List<LogActividad> lista = new List<LogActividad>();
                using (SqlConnection conn = Conexion.Conexion.conectar())
                {
                    conn.Open();
                    string query = "SELECT * FROM log_actividad WHERE id_Usuario = @idUsuario";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idUsuario", idUsuario);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        LogActividad log = new LogActividad();
                        log.Id_Log = Convert.ToInt32(reader["id_Log"]);
                        log.Id_Usuario = Convert.ToInt32(reader["id_Usuario"]);
                        log.Accion = reader["accion"].ToString();
                        log.Fecha = Convert.ToDateTime(reader["fecha"]);
                        lista.Add(log);
                    }
                }
                return lista;
            }
            public static List<LogActividad> ConsultarPorFechas(DateTime inicio, DateTime fin)
            {
                List<LogActividad> lista = new List<LogActividad>();
                using (SqlConnection conn = Conexion.Conexion.conectar())
                {
                    conn.Open();
                    string query = "SELECT * FROM log_actividad WHERE fecha BETWEEN @inicio AND @fin";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@inicio", inicio);
                    cmd.Parameters.AddWithValue("@fin", fin);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        LogActividad log = new LogActividad();
                        log.Id_Log = Convert.ToInt32(reader["id_Log"]);
                        log.Id_Usuario = Convert.ToInt32(reader["id_Usuario"]);
                        log.Accion = reader["accion"].ToString();
                        log.Fecha = Convert.ToDateTime(reader["fecha"]);
                        lista.Add(log);
                    }
                }
                return lista;
            }

    }
}
