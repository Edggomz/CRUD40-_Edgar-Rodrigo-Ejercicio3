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
using Modelos.Entidades;
using Vistas.Formularios;
using static System.Collections.Specialized.BitVector32;

namespace Vistas.Controles
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            txtContraseña.PasswordChar = '*';
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool valido = true;

            // ---------------- VALIDACIÓN DE CAMPOS ----------------
            if (string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                errorProvider1.SetError(txtCorreo, "Campo obligatorio");
                valido = false;
            }

            if (string.IsNullOrWhiteSpace(txtContraseña.Text))
            {
                errorProvider1.SetError(txtContraseña, "Campo obligatorio");
                valido = false;
            }

            if (!Regex.IsMatch(txtCorreo.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errorProvider1.SetError(txtCorreo, "Correo inválido");
                valido = false;
            }

            if (!valido) return;

            // ---------------- AUTENTICAR USUARIO ----------------
            Usuario usuario = AutenticarUsuario(txtCorreo.Text, txtContraseña.Text);

            if (usuario == null)
            {
                MessageBox.Show("Credenciales inválidas. Verifique su correo o contraseña.",
                                "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ---------------- GUARDAR SESIÓN ----------------
            Sesion.IniciarSesion(usuario.Id_Usuario, usuario.Nombre_Usuario, usuario.Rol);

            MessageBox.Show($"Inicio de sesión exitoso.\nBienvenido {Sesion.NombreUsuarioActivo} ({Sesion.RolUsuarioActivo})",
                            "Acceso concedido", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // ---------------- ABRIR FORM PRINCIPAL ----------------
            txtCorreo.Clear();
            txtContraseña.Clear();

            frmPrincipal principal = new frmPrincipal(usuario);
            principal.Show();
            this.Hide();
        }

        // ---------------- FUNCIÓN DE AUTENTICACIÓN ----------------
        private Usuario AutenticarUsuario(string correo, string contraseña)
        {
            using (SqlConnection conn = Conexion.conectar())
            {
                conn.Open();

                string query = @"
                    SELECT 
                        u.id_Usuario, 
                        u.nombre_Usuario, 
                        u.clave, 
                        u.correo, 
                        u.id_Rol, 
                        r.nombre_Rol
                    FROM usuario u
                    JOIN rol r ON u.id_Rol = r.id_Rol
                    WHERE u.correo = @correo AND u.clave = @clave";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@correo", correo);
                    cmd.Parameters.AddWithValue("@clave", EncriptarContraseña(contraseña));

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        Usuario u = new Usuario
                        {
                            Id_Usuario = Convert.ToInt32(reader["id_Usuario"]),
                            Nombre_Usuario = reader["nombre_Usuario"].ToString(),
                            Clave = reader["clave"].ToString(),
                            Correo = reader["correo"].ToString(),
                            Id_Rol = Convert.ToInt32(reader["id_Rol"]),
                            Rol = reader["nombre_Rol"].ToString()
                        };

                        return u;
                    }
                    return null;
                }
            }
        }

        // ---------------- ENCRIPTAR CONTRASEÑA ----------------
        private string EncriptarContraseña(string contraseña)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(contraseña);
                byte[] hash = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }

        // ---------------- CERRAR APLICACIÓN ----------------
        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Application.Exit();
        }
    }
}
