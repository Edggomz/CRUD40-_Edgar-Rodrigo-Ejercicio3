using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Modelos.Conexion;
using Vistas.Controles;
using Vistas.Formularios;

namespace Vistas
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (NoHayUsuariosRegistrados())
            {
                Application.Run(new frmRegistro());
            }
            else
            {
                Application.Run(new frmLogin());
            }
        }

        static bool NoHayUsuariosRegistrados()
        {
            using (SqlConnection conn = Conexion.conectar())
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM usuario";
                SqlCommand cmd = new SqlCommand(query, conn);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count == 0;
            }
        }
    }
}

