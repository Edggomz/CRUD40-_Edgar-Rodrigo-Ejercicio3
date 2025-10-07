using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Modelos.Conexion;

namespace Vistas.Controles
{
    public partial class frmRegistro : Form
    {
        public frmRegistro()
        {
            InitializeComponent();
        }

        private void frmRegistro_Load(object sender, EventArgs e)
        {
            txtNombreUsuario.MaxLength = 50;
            txtCorreo.MaxLength = 100;
            txtContraseña.MaxLength = 64;
        }

        private void txtNombreUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private bool UsuarioExiste(string nombreUsuario, string correo)
        {
            using (SqlConnection conn = Conexion.conectar())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM usuario WHERE nombre_Usuario = @nombre OR correo = @correo";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nombre", nombreUsuario);
                cmd.Parameters.AddWithValue("@correo", correo);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        private int ObtenerIdRolAdministrador()
        {
            using (SqlConnection conn = Conexion.conectar())
            {
                conn.Open();
                string query = "SELECT id_Rol FROM rol WHERE nombre_Rol = 'Administrador'";
                SqlCommand cmd = new SqlCommand(query, conn);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private string EncriptarContraseña(string contraseña)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(contraseña);
                byte[] hash = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }

        private void btnRegistrar_Click_1(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool valido = true;

            string nombre = txtNombreUsuario.Text.Trim();
            string correo = txtCorreo.Text.Trim();
            string contraseña = txtContraseña.Text;

            if (string.IsNullOrWhiteSpace(nombre) || nombre.Length > 50 || !Regex.IsMatch(nombre, @"^[a-zA-Z\s]+$"))
            {
                errorProvider1.SetError(txtNombreUsuario, "Nombre inválido (solo letras, máx. 50)");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(correo) || correo.Length > 100 || !Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errorProvider1.SetError(txtCorreo, "Correo inválido (máx. 100)");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(contraseña) || contraseña.Length < 1 || contraseña.Length > 64)
            {
                errorProvider1.SetError(txtContraseña, "Contraseña entre 1 y 64 caracteres");
                valido = false;
            }

            if (!valido) return;

            if (UsuarioExiste(nombre, correo))
            {
                MessageBox.Show("El nombre de usuario o correo ya están registrados");
                return;
            }

            string contraseñaEncriptada = EncriptarContraseña(contraseña);
            int idRolAdministrador = ObtenerIdRolAdministrador();

            try
            {
                using (SqlConnection conn = Conexion.conectar())
                {
                    conn.Open();
                    string query = "INSERT INTO usuario (nombre_Usuario, correo, clave, id_Rol) " +
                                   "VALUES (@nombre, @correo, @contraseña, @idRol)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@correo", correo);
                    cmd.Parameters.AddWithValue("@contraseña", contraseñaEncriptada);
                    cmd.Parameters.AddWithValue("@idRol", idRolAdministrador);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Administrador creado correctamente", "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                frmLogin login = new frmLogin();
                login.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al registrar administrador: " + ex.Message);
            }
        }

        private void txtNombreUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Application.Exit();
        }
    }
}
