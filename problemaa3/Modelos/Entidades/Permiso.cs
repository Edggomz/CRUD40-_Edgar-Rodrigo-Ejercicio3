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
    internal class Permiso
    {
        private int id_Rol;
        private string nombre_Rol;
        private string descripcion;
        private string nombre_Permiso;
        private int id_Permiso;






        public int Id_Rol { get => id_Rol; set => id_Rol = value; }
        public string Nombre_Rol { get => nombre_Rol; set => nombre_Rol = value; }
        public string Descripcion { get => descripcion; set => descripcion = value; }
        public string Nombre_Permiso { get => nombre_Permiso; set => nombre_Permiso = value; }
        public int Id_Permiso { get => id_Permiso; set => id_Permiso = value; }
        public bool RegistrarRol()
        {
            try
            {
                SqlConnection conn = Conexion.Conexion.conectar();
                string query = "INSERT INTO rol (nombre_Rol, descripcion) VALUES (@nombre, @descripcion)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nombre", nombre_Rol);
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

        public static List<Roles> ConsultarTodos()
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
        public static DataTable CargarRoles()
        {
            SqlConnection conn = Conexion.Conexion.conectar();
            string query = "SELECT id_Rol, nombre_Rol FROM rol";
            SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);
            return tabla;
        }

        public bool EliminarRol()
        {
            try
            {
                SqlConnection conn = Conexion.Conexion.conectar();
                string query = "DELETE FROM rol WHERE id_Rol = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id_Rol);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar rol: " + ex.Message);
                return false;
            }
        }
        public bool EditarRol()
        {
            try
            {
                SqlConnection conn = Conexion.Conexion.conectar();
                string query = "UPDATE rol SET nombre_Rol = @nombre, descripcion = @descripcion WHERE id_Rol = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nombre", nombre_Rol);
                cmd.Parameters.AddWithValue("@descripcion", descripcion);
                cmd.Parameters.AddWithValue("@id", id_Rol);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar rol: " + ex.Message);
                return false;
            }
        }

        public bool AsignarPermiso(int idPermiso)
        {
            try
            {
                SqlConnection conn = Conexion.Conexion.conectar();
                string query = "INSERT INTO rol_permiso (id_Rol, id_Permiso) VALUES (@idRol, @idPermiso)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@idRol", id_Rol);
                cmd.Parameters.AddWithValue("@idPermiso", idPermiso);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al asignar permiso: " + ex.Message);
                return false;
            }
        }
        public bool PermisoYaAsignado(int idPermiso)
        {
            SqlConnection conn = Conexion.Conexion.conectar();
            string query = "SELECT COUNT(*) FROM rol_permiso WHERE id_Rol = @idRol AND id_Permiso = @idPermiso";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@idRol", id_Rol);
            cmd.Parameters.AddWithValue("@idPermiso", idPermiso);
            int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
            return cantidad > 0;
        }
        public bool EliminarPermiso(int idPermiso)
        {
            try
            {
                SqlConnection conn = Conexion.Conexion.conectar();
                string query = "DELETE FROM rol_permiso WHERE id_Rol = @idRol AND id_Permiso = @idPermiso";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@idRol", id_Rol);
                cmd.Parameters.AddWithValue("@idPermiso", idPermiso);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar permiso: " + ex.Message);
                return false;
            }
        }
        public bool EliminarTodosLosPermisos()
        {
            try
            {
                SqlConnection conn = Conexion.Conexion.conectar();
                string query = "DELETE FROM rol_permiso WHERE id_Rol = @idRol";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@idRol", id_Rol);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar todos los permisos del rol: " + ex.Message);
                return false;
            }
        }
        public static List<Permiso> ConsultarPermisos(int idRol)
        {
            List<Permiso> lista = new List<Permiso>();
            SqlConnection conn = Conexion.Conexion.conectar();
            string query = "SELECT p.id_Permiso, p.nombre_Permiso, p.descripcion " +
                           "FROM rol_permiso rp " +
                           "JOIN permiso p ON rp.id_Permiso = p.id_Permiso " +
                           "WHERE rp.id_Rol = @idRol";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@idRol", idRol);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Permiso p = new Permiso();
                p.Id_Permiso = Convert.ToInt32(reader["id_Permiso"]);
                p.Nombre_Permiso = reader["nombre_Permiso"].ToString();
                p.Descripcion = reader["descripcion"].ToString();
                lista.Add(p);
            }
            return lista;
        }
        public static DataTable CargarRolesConPermisos()
        {
            SqlConnection conn = Conexion.Conexion.conectar();
            string query = "SELECT r.nombre_Rol, p.nombre_Permiso " +
                           "FROM rol r " +
                           "JOIN rol_permiso rp ON r.id_Rol = rp.id_Rol " +
                           "JOIN permiso p ON rp.id_Permiso = p.id_Permiso";
            SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
            DataTable tabla = new DataTable();
            adapter.Fill(tabla);
            return tabla;
        }


    }
}
