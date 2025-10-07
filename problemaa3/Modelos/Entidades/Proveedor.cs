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
    public class Proveedor

    {
        private int id_Proveedor;
        private string nombre_Proveedor;
        private string direccion;
        private string telefono;
        private string correo;

        public int Id_Proveedor { get => id_Proveedor; set => id_Proveedor = value; }
        public string Nombre_Proveedor { get => nombre_Proveedor; set => nombre_Proveedor = value; }
        public string Direccion { get => direccion; set => direccion = value; }
        public string Telefono { get => telefono; set => telefono = value; }
        public string Correo { get => correo; set => correo = value; }

        public bool RegistrarProveedor()
        {
            using (SqlConnection conn = Conexion.Conexion.conectar())
            {
                string query = @"INSERT INTO proveedor (nombre_Proveedor, direccion, telefono, correo)
                             VALUES (@nombre, @direccion, @telefono, @correo)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", Nombre_Proveedor);
                    cmd.Parameters.AddWithValue("@direccion", Direccion);
                    cmd.Parameters.AddWithValue("@telefono", Telefono);
                    cmd.Parameters.AddWithValue("@correo", Correo);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
        }

        public bool EditarProveedor()
        {
            using (SqlConnection conn = Conexion.Conexion.conectar())
            {
                string query = @"UPDATE proveedor 
                         SET nombre_Proveedor = @nombre, 
                             direccion = @direccion, 
                             telefono = @telefono, 
                             correo = @correo 
                         WHERE id_Proveedor = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", Nombre_Proveedor);
                    cmd.Parameters.AddWithValue("@direccion", Direccion);
                    cmd.Parameters.AddWithValue("@telefono", Telefono);
                    cmd.Parameters.AddWithValue("@correo", Correo);
                    cmd.Parameters.AddWithValue("@id", Id_Proveedor);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected == 1;
                }
            }
        }

        public bool EliminarProveedor()
        {
            using (SqlConnection conn = Conexion.Conexion.conectar())
            {
                conn.Open();

                // Verificar si hay productos relacionados
                string checkQuery = "SELECT COUNT(*) FROM producto WHERE id_Proveedor = @id";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    checkCmd.Parameters.AddWithValue("@id", Id_Proveedor);
                    int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                    if (count > 0)
                    {
                        MessageBox.Show("No se puede eliminar el proveedor porque tiene productos registrados.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }

                // Si no hay productos, eliminar proveedor
                string deleteQuery = "DELETE FROM proveedor WHERE id_Proveedor = @id";
                using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn))
                {
                    deleteCmd.Parameters.AddWithValue("@id", Id_Proveedor);
                    deleteCmd.ExecuteNonQuery();
                    return true;
                }
            }
        }


        public bool CambiarEstado(bool nuevoEstado)
        {
            using (SqlConnection conn = Conexion.Conexion.conectar())
            {
                string query = "UPDATE proveedor SET estado = @estado WHERE id_Proveedor = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@estado", nuevoEstado);
                    cmd.Parameters.AddWithValue("@id", Id_Proveedor);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
        }

        public static bool ExisteProveedor(string nombre)
        {
            using (SqlConnection conn = Conexion.Conexion.conectar())
            {
                string query = "SELECT COUNT(*) FROM proveedor WHERE nombre_Proveedor = @nombre";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    conn.Open();
                    int cantidad = Convert.ToInt32(cmd.ExecuteScalar());
                    return cantidad > 0;
                }
            }
        }

        public static Proveedor ConsultarPorNombre(string nombre)
        {
            using (SqlConnection conn = Conexion.Conexion.conectar())
            {
                string query = "SELECT * FROM proveedor WHERE nombre_Proveedor = @nombre";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Proveedor
                            {
                                Id_Proveedor = Convert.ToInt32(reader["id_Proveedor"]),
                                Nombre_Proveedor = reader["nombre_Proveedor"].ToString(),
                                Direccion = reader["direccion"].ToString(),
                                Telefono = reader["telefono"].ToString(),
                                Correo = reader["correo"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }
        public static List<Proveedor> ConsultarTodos()
        {
            List<Proveedor> lista = new List<Proveedor>();
            using (SqlConnection conn = Conexion.Conexion.conectar())
            {
                string query = "SELECT id_Proveedor, nombre_Proveedor, direccion, telefono, correo FROM proveedor";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Proveedor
                            {
                                Id_Proveedor = Convert.ToInt32(reader["id_Proveedor"]),
                                Nombre_Proveedor = reader["nombre_Proveedor"].ToString(),
                                Direccion = reader["direccion"].ToString(),
                                Telefono = reader["telefono"].ToString(),
                                Correo = reader["correo"].ToString()
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public static DataTable CargarProveedores()
        {
            using (SqlConnection conn = Conexion.Conexion.conectar())
            {
                string query = "SELECT id_Proveedor, nombre_Proveedor, direccion, telefono, correo FROM proveedor";
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    DataTable tabla = new DataTable();
                    adapter.Fill(tabla);
                    return tabla;
                }
            }
        }

        public static DataTable BuscarProveedor(string busqueda)
        {
            using (SqlConnection conn = Conexion.Conexion.conectar())
            {
                string query = @"SELECT id_Proveedor, nombre_Proveedor, direccion, telefono, correo 
                             FROM proveedor 
                             WHERE nombre_Proveedor LIKE @busqueda";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@busqueda", "%" + busqueda.Trim() + "%");

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable tabla = new DataTable();
                        adapter.Fill(tabla);
                        return tabla;
                    }
                }
            }
        }

    }
}

