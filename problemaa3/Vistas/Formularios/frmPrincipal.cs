using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Modelos.Entidades;
using Vistas.Controles;

namespace Vistas.Formularios
{

    public partial class frmPrincipal : Form
    {
        private Usuario usuarioActual;

        public frmPrincipal()
        {
            InitializeComponent();
        }

        public frmPrincipal(Usuario usuario)
        {
            InitializeComponent();
            usuarioActual = usuario;
        }

        private void AbrirFormulario(Form formulario)
        {
            if (panelContenedor.Controls.Count > 0)
                panelContenedor.Controls[0].Dispose();

            formulario.TopLevel = false;
            formulario.Dock = DockStyle.Fill;
            panelContenedor.Controls.Add(formulario);
            panelContenedor.Tag = formulario;
            formulario.Show();
        }

        // -------------------- BOTONES DEL MENÚ --------------------

        private void btnGestionarProducto_Click(object sender, EventArgs e)
        {
            if (!Sesion.EsAdministrador() && !Sesion.EsAlmacenista())
            {
                MessageBox.Show("Acceso denegado. Solo el administrador o el almacenista pueden acceder a la gestión de productos.",
                                "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AbrirFormulario(new frmProductos(usuarioActual));
        }

        private void btnGestionarInventario_Click(object sender, EventArgs e)
        {
            if (!Sesion.EsAdministrador() && !Sesion.EsAlmacenista())
            {
                MessageBox.Show("Acceso denegado. Solo el administrador o el almacenista pueden acceder al inventario.",
                                "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AbrirFormulario(new frmInventario());
        }

        private void btnGestionarProveedores_Click(object sender, EventArgs e)
        {
            if (!Sesion.EsAdministrador())
            {
                MessageBox.Show("Acceso denegado. Solo el administrador puede acceder a la gestión de proveedores.",
                                "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AbrirFormulario(new frmProvedores());
        }

        private void btnGestionarVentas_Click(object sender, EventArgs e)
        {
            if (!Sesion.EsAdministrador() && !Sesion.EsVendedor())
            {
                MessageBox.Show("Acceso denegado. Solo el administrador o el vendedor pueden acceder a las ventas.",
                                "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AbrirFormulario(new frmVentas());
        }

        private void btnGestionarUsuarios_Click(object sender, EventArgs e)
        {
            if (!Sesion.EsAdministrador())
            {
                MessageBox.Show("Acceso denegado. Solo el administrador puede gestionar usuarios.",
                                "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AbrirFormulario(new frmRegistroUsuario());
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            if (!Sesion.EsAdministrador())
            {
                MessageBox.Show("Acceso denegado. Solo el administrador puede acceder a los reportes.",
                                "Acceso restringido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AbrirFormulario(new frmReportes());
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Deseas cerrar sesión?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Hide();
                frmLogin login = new frmLogin();
                login.Show();
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
        }
    }
}
