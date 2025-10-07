using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Modelos.Entidades
{
    internal class Roles
    {
        private int id_Rol;
        private string nombre_Rol;
        private string descripcion;

        public int Id_Rol { get => id_Rol; set => id_Rol = value; }
        public string Nombre_Rol { get => nombre_Rol; set => nombre_Rol = value; }
        public string Descripcion { get => descripcion; set => descripcion = value; }

        public bool RegistrarRol()
        {
            try
            {
                SqlConnection conn = Conexion.Conexion.conectar();
                string query = "INSERT INTO rol (nombre_Rol, descripcion) VALUES (@nombre_Rol, @descripcion)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nombre_Rol", nombre_Rol);
                cmd.Parameters.AddWithValue("@descripcion", descripcion);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar rol: " + ex.Message);
                return false;
            }
        }
        public bool ExisteRol(string nombre)
        {
            SqlConnection conn = Conexion.Conexion.conectar();
            string query = "SELECT COUNT(*) FROM rol WHERE nombre_Rol = @nombre";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
            return cantidad > 0;
        }
        public static DataTable CargarRoles()
        {
            SqlConnection conn = Conexion.Conexion.conectar();
            string query = "SELECT id_Rol, nombre_Rol FROM rol";
            SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);
            return tabla;
        }

        public static List<Roles> ObtenerTodos()
        {
            List<Roles> lista = new List<Roles>();
            using (SqlConnection conn = Conexion.Conexion.conectar())
            {
                conn.Open();
                string query = "SELECT * FROM rol";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Roles rol = new Roles();
                    rol.Id_Rol = Convert.ToInt32(reader["id_Rol"]);
                    rol.Nombre_Rol = reader["nombre_Rol"].ToString();
                    rol.Descripcion = reader["descripcion"].ToString();
                    lista.Add(rol);
                }
            }
            return lista;
        }
    }
}
