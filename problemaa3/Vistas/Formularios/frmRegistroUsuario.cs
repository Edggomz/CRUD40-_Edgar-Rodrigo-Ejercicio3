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
using Vistas.Controles;

namespace Vistas.Formularios
{
    public partial class frmRegistroUsuario : Form
    {
            private string contraseñaHashActual = null;

            public frmRegistroUsuario()
            {
                InitializeComponent();
                this.Load += frmRegistroUsuario_Load;
                txtBuscar.TextChanged += txtBuscar_TextChanged;
                dgvActualizar.CellClick += dgvActualizar_CellClick;
                btnActualizar.Click += btnActualizar_Click;
                btnEliminar.Click += btnEliminar_Click;
                btnIniciarSesion.Click += btnIniciarSesion_Click;
                txtNombreUsuario.KeyPress += ValidarSoloLetras;
                txtCorreo.KeyPress += ValidarEmailCaracteres;
                txtContraseña.KeyPress += ValidarContraseñaCaracteres;
                txtNombreActualizar.KeyPress += ValidarSoloLetras;
                txtEmailActualizar.KeyPress += ValidarEmailCaracteres;
                txtContrasenaActualizar.KeyPress += ValidarContraseñaCaracteres;
            }

            private void frmRegistroUsuario_Load(object sender, EventArgs e)
            {
                if (!Sesion.EsAdministrador())
                {
                    MessageBox.Show("Acceso denegado. Solo el administrador puede gestionar usuarios.", "Acceso", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    this.Close();
                    return;
                }
                cmbRoles.DropDownStyle = ComboBoxStyle.DropDownList;
                cmbRoles.MaxDropDownItems = 10;
                txtNombreUsuario.MaxLength = 50;
                txtCorreo.MaxLength = 100;
                txtContraseña.MaxLength = 64;
                txtNombreActualizar.MaxLength = 50;
                txtEmailActualizar.MaxLength = 100;
                txtContrasenaActualizar.MaxLength = 64;
                dgvActualizar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvActualizar.MultiSelect = false;
                dgvActualizar.ReadOnly = true;
                dgvActualizar.AllowUserToAddRows = false;
                dgvActualizar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                CargarRoles();
                CargarUsuarios();
            }

            #region Validaciones KeyPress
            private void ValidarSoloLetras(object sender, KeyPressEventArgs e)
            {
                if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
                    e.Handled = true;
            }

            private void ValidarEmailCaracteres(object sender, KeyPressEventArgs e)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) &&
                    e.KeyChar != '@' && e.KeyChar != '.' && e.KeyChar != '-' && e.KeyChar != '_')
                    e.Handled = true;
            }

            private void ValidarContraseñaCaracteres(object sender, KeyPressEventArgs e)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) &&
                    !"!@#$%^&*()_+-=[]{}|;:',.<>?/".Contains(e.KeyChar))
                    e.Handled = true;
            }
            #endregion

            #region Carga Roles / Usuarios
            private void CargarRoles()
            {
                try
                {
                    using (SqlConnection conn = Conexion.conectar())
                    {
                        string query = "SELECT id_Rol, nombre_Rol FROM rol WHERE nombre_Rol IN ('Vendedor', 'Almacenista')";
                        SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                        DataTable tabla = new DataTable();
                        adapter.Fill(tabla);

                        cmbRoles.DisplayMember = "nombre_Rol";
                        cmbRoles.ValueMember = "id_Rol";
                        cmbRoles.DataSource = tabla;

                        cbRolActualizar.DisplayMember = "nombre_Rol";
                        cbRolActualizar.ValueMember = "id_Rol";
                        cbRolActualizar.DataSource = tabla.Copy();
                        cbRolActualizar.SelectedIndex = -1;
                        cmbRoles.SelectedIndex = -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar roles: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            private void CargarUsuarios()
            {
                try
                {
                    using (SqlConnection conn = Conexion.conectar())
                    {
                        string query = "SELECT u.id_Usuario, u.nombre_Usuario, u.correo, r.nombre_Rol " +
                                       "FROM usuario u INNER JOIN rol r ON u.id_Rol = r.id_Rol";
                        SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                        DataTable tabla = new DataTable();
                        adapter.Fill(tabla);
                        dgvActualizar.DataSource = tabla;
                        if (dgvActualizar.Columns.Count > 0)
                        {
                            dgvActualizar.Columns["id_Usuario"].HeaderText = "ID";
                            dgvActualizar.Columns["nombre_Usuario"].HeaderText = "Nombre";
                            dgvActualizar.Columns["correo"].HeaderText = "Correo";
                            dgvActualizar.Columns["nombre_Rol"].HeaderText = "Rol";
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar usuarios: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            #endregion

            #region Búsqueda en vivo
            private void txtBuscar_TextChanged(object sender, EventArgs e)
            {
                try
                {
                    using (SqlConnection conn = Conexion.conectar())
                    {
                        string query = "SELECT u.id_Usuario, u.nombre_Usuario, u.correo, r.nombre_Rol " +
                                       "FROM usuario u INNER JOIN rol r ON u.id_Rol = r.id_Rol " +
                                       "WHERE u.nombre_Usuario LIKE @busqueda OR u.correo LIKE @busqueda";
                        SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                        adapter.SelectCommand.Parameters.AddWithValue("@busqueda", "%" + txtBuscar.Text.Trim() + "%");
                        DataTable tabla = new DataTable();
                        adapter.Fill(tabla);
                        dgvActualizar.DataSource = tabla;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error en búsqueda: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            #endregion

            #region Seleccionar fila -> autocompletar campos
            private void dgvActualizar_CellClick(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex < 0) return;
                try
                {
                    DataGridViewRow fila = dgvActualizar.Rows[e.RowIndex];
                    if (fila.Cells["nombre_Usuario"].Value == null) return;

                    txtNombreActualizar.Text = fila.Cells["nombre_Usuario"].Value.ToString();
                    txtEmailActualizar.Text = fila.Cells["correo"].Value.ToString();
                    cbRolActualizar.Text = fila.Cells["nombre_Rol"].Value.ToString();

                    int idUsuario = Convert.ToInt32(fila.Cells["id_Usuario"].Value);
                    using (SqlConnection conn = Conexion.conectar())
                    {
                        string q = "SELECT clave FROM usuario WHERE id_Usuario = @id";
                        using (SqlCommand cmd = new SqlCommand(q, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", idUsuario);
                            conn.Open();
                            object result = cmd.ExecuteScalar();
                            contraseñaHashActual = result == null ? null : result.ToString();
                        }
                    }
                    txtContrasenaActualizar.Text = string.Empty;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al seleccionar usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            #endregion

            #region Actualizar usuario
            private void btnActualizar_Click(object sender, EventArgs e)
            {
                errorProvider1.Clear();
                bool valido = true;

                if (dgvActualizar.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione un usuario para actualizar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string nombre = txtNombreActualizar.Text.Trim();
                string correo = txtEmailActualizar.Text.Trim();
                string nuevaContraseña = txtContrasenaActualizar.Text;
                int idRol = cbRolActualizar.SelectedIndex >= 0 ? Convert.ToInt32(cbRolActualizar.SelectedValue) : -1;
                if (string.IsNullOrWhiteSpace(nombre) || nombre.Length > 50 || !Regex.IsMatch(nombre, @"^[a-zA-Z\s]+$"))
                {
                    errorProvider1.SetError(txtNombreActualizar, "Nombre inválido (solo letras, máx 50).");
                    valido = false;
                }

                if (string.IsNullOrWhiteSpace(correo) || correo.Length > 100 || !Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    errorProvider1.SetError(txtEmailActualizar, "Correo inválido.");
                    valido = false;
                }

                if (!string.IsNullOrEmpty(nuevaContraseña) && (nuevaContraseña.Length < 8 || nuevaContraseña.Length > 64))
                {
                    errorProvider1.SetError(txtContrasenaActualizar, "Contraseña inválida (8-64 caracteres).");
                    valido = false;
                }

                if (idRol == -1)
                {
                    errorProvider1.SetError(cbRolActualizar, "Seleccione un rol.");
                    valido = false;
                }

                if (!valido) return;

                try
                {
                    int idUsuario = Convert.ToInt32(dgvActualizar.CurrentRow.Cells["id_Usuario"].Value);
                    string claveParaGuardar;

                    if (string.IsNullOrEmpty(nuevaContraseña))
                    {
                        claveParaGuardar = contraseñaHashActual ?? string.Empty;
                    }
                    else
                    {
                        claveParaGuardar = EncriptarContraseña(nuevaContraseña);
                    }

                    using (SqlConnection conn = Conexion.conectar())
                    {
                        string query = "UPDATE usuario SET nombre_Usuario = @nombre, correo = @correo, clave = @clave, id_Rol = @idRol WHERE id_Usuario = @id";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@nombre", nombre);
                            cmd.Parameters.AddWithValue("@correo", correo);
                            cmd.Parameters.AddWithValue("@clave", claveParaGuardar);
                            cmd.Parameters.AddWithValue("@idRol", idRol);
                            cmd.Parameters.AddWithValue("@id", idUsuario);
                            conn.Open();
                            int filas = cmd.ExecuteNonQuery();
                            if (filas > 0)
                            {
                                MessageBox.Show("Usuario actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("No se actualizó ningún registro. Verifique la selección.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }

                    CargarUsuarios();
                    LimpiarCamposActualizar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            private void LimpiarCamposActualizar()
            {
                txtNombreActualizar.Clear();
                txtEmailActualizar.Clear();
                txtContrasenaActualizar.Clear();
                cbRolActualizar.SelectedIndex = -1;
                contraseñaHashActual = null;
            }
            #endregion

            #region Eliminar usuario
            private void btnEliminar_Click(object sender, EventArgs e)
            {
                if (dgvActualizar.CurrentRow == null)
                {
                    MessageBox.Show("Seleccione un usuario para eliminar.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DialogResult dr = MessageBox.Show("¿Seguro desea eliminar el usuario seleccionado?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr != DialogResult.Yes) return;

                try
                {
                    int idUsuario = Convert.ToInt32(dgvActualizar.CurrentRow.Cells["id_Usuario"].Value);
                    using (SqlConnection conn = Conexion.conectar())
                    {
                        string query = "DELETE FROM usuario WHERE id_Usuario = @id";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", idUsuario);
                            conn.Open();
                            int filas = cmd.ExecuteNonQuery();
                            if (filas > 0)
                            {
                                MessageBox.Show("Usuario eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("No se eliminó ningún registro.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                    CargarUsuarios();
                    LimpiarCamposActualizar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            #endregion

            #region Crear usuario (Registro)
            private void btnIniciarSesion_Click(object sender, EventArgs e)
            {
                errorProvider1.Clear();
                bool valido = true;

                string nombre = txtNombreUsuario.Text.Trim();
                string correo = txtCorreo.Text.Trim();
                string contraseña = txtContraseña.Text;
                int idRol = cmbRoles.SelectedIndex >= 0 ? Convert.ToInt32(cmbRoles.SelectedValue) : -1;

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

                if (string.IsNullOrWhiteSpace(contraseña) || contraseña.Length < 8 || contraseña.Length > 64)
                {
                    errorProvider1.SetError(txtContraseña, "Contraseña entre 8 y 64 caracteres");
                    valido = false;
                }

                if (idRol == -1)
                {
                    errorProvider1.SetError(cmbRoles, "Seleccione un rol");
                    valido = false;
                }

                if (!valido) return;

                try
                {
                    if (UsuarioExiste(nombre, correo))
                    {
                        MessageBox.Show("El nombre de usuario o correo ya están registrados", "Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string contraseñaEncriptada = EncriptarContraseña(contraseña);

                    using (SqlConnection conn = Conexion.conectar())
                    {
                        string query = "INSERT INTO usuario (nombre_Usuario, correo, clave, id_Rol) " +
                                       "VALUES (@nombre, @correo, @contraseña, @idRol)";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@nombre", nombre);
                            cmd.Parameters.AddWithValue("@correo", correo);
                            cmd.Parameters.AddWithValue("@contraseña", contraseñaEncriptada);
                            cmd.Parameters.AddWithValue("@idRol", idRol);
                            conn.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Usuario creado correctamente", "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    CargarUsuarios();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al registrar usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        private bool UsuarioExiste(string nombreUsuario, string correo)
        {
            try
            {
                using (SqlConnection conn = Conexion.conectar())
                {
                    string query = "SELECT COUNT(*) FROM usuario WHERE nombre_Usuario = @nombre OR correo = @correo";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombreUsuario);
                        cmd.Parameters.AddWithValue("@correo", correo);
                        conn.Open();
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error comprobando existencia: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return true;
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

            private void LimpiarCampos()
            {
                txtNombreUsuario.Clear();
                txtCorreo.Clear();
                txtContraseña.Clear();
                cmbRoles.SelectedIndex = -1;
            }
            #endregion
    }
}


