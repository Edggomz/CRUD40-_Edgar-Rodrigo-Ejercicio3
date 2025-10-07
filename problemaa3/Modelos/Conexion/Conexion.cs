using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Modelos.Conexion
{
    public class Conexion
    {
        private static string servidor = "\\SQLEXPRESS"; 
        private static string dbdata = "PROYECTO_CRUD40EdgarBLANCO"; 

        public static SqlConnection conectar()
        {
            string cadena = $"Data Source={servidor};Initial Catalog={dbdata};Integrated Security=true";

            try
            {
                SqlConnection conexion = new SqlConnection(cadena);
                return conexion; 
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo construir la conexión. Verifica el servidor o la base de datos.\n\n" +
                                "Detalles técnicos: " + ex.Message,
                                "Error de conexión",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return null;
            }
        }
    }
}



