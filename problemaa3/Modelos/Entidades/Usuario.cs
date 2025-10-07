using Modelos.Conexion;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Modelos.Entidades
{
    public class Usuario
    {
        private int id_Usuario;
        private string nombre_Usuario;
        private string clave;
        private string correo;
        private bool estado;
        private DateTime fecha_creacion;
        private int id_Rol;
        private string rol;

        public int Id_Usuario { get => id_Usuario; set => id_Usuario = value; }
        public string Nombre_Usuario { get => nombre_Usuario; set => nombre_Usuario = value; }
        public string Clave { get => clave; set => clave = value; }
        public string Correo { get => correo; set => correo = value; }
        public bool Estado { get => estado; set => estado = value; }
        public DateTime Fecha_Creacion { get => fecha_creacion; set => fecha_creacion = value; }
        public int Id_Rol { get => id_Rol; set => id_Rol = value; }
        public string Rol { get => rol; set => rol = value; }

        public bool RegistrarUsuario()
        {
            try
            {
                SqlConnection conn = Conexion.Conexion.conectar();
                string query = "INSERT INTO usuario (nombre_Usuario, clave, correo, estado, fecha_creacion, id_Rol) " +
                               "VALUES (@nombre_Usuario, @clave, @correo, @estado, @fecha_creacion, @id_Rol)";
                SqlCommand insertar = new SqlCommand(query, conn);

                string claveEncriptada = BCrypt.Net.BCrypt.HashPassword(clave);

                insertar.Parameters.AddWithValue("@nombre_Usuario", nombre_Usuario);
                insertar.Parameters.AddWithValue("@clave", claveEncriptada);
                insertar.Parameters.AddWithValue("@correo", correo);
                insertar.Parameters.AddWithValue("@estado", estado);
                insertar.Parameters.AddWithValue("@fecha_creacion", fecha_creacion);
                insertar.Parameters.AddWithValue("@id_Rol", id_Rol);

                insertar.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar usuario: " + ex.Message);
                return false;
            }
        }

        public bool VerificarLogin(string nombreUsuario, string claveIngresada)
        {
            string hashEnBaseDeDatos = "";
            SqlConnection conn = Conexion.Conexion.conectar();
            string query = "SELECT clave FROM usuario WHERE nombre_Usuario = @nombre_Usuario AND estado = 1";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@nombre_Usuario", nombreUsuario);

            object resultado = cmd.ExecuteScalar();
            if (resultado == null)
            {
                return false;
            }
            else
            {
                hashEnBaseDeDatos = resultado.ToString();
                return BCrypt.Net.BCrypt.Verify(claveIngresada, hashEnBaseDeDatos);
            }
        }

        public static DataTable cargarRol()
        {
            SqlConnection conn = Conexion.Conexion.conectar();
            string querycargar = "SELECT Id_Roles,Nombre from Roles;";
            SqlDataAdapter dt = new SqlDataAdapter(querycargar, conn);
            DataTable tabla = new DataTable();
            dt.Fill(tabla);
            return tabla;
        }

    }

}
