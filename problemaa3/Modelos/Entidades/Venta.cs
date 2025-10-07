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
    public class Venta
    {

        public int Id_Venta { get; set; }
        public int Id_Usuario { get; set; }
        public decimal Total { get; set; }

        public bool RegistrarVentas(List<DetalleVenta> detalles)
        {

            using (SqlConnection conn = Conexion.Conexion.conectar())
            {
                conn.Open();
                SqlTransaction transaccion = conn.BeginTransaction();

                try
                {
                    string queryVenta = @"INSERT INTO venta (id_Usuario, total)
                                  VALUES (@id_Usuario, @total);
                                  SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdVenta = new SqlCommand(queryVenta, conn, transaccion);
                    cmdVenta.Parameters.AddWithValue("@id_Usuario", Id_Usuario);
                    cmdVenta.Parameters.AddWithValue("@total", Total);
                    int idVentaGenerado = Convert.ToInt32(cmdVenta.ExecuteScalar());

                    foreach (var detalle in detalles)
                    {
                        string queryDetalle = @"INSERT INTO detalle_venta (id_Venta, id_Producto, cantidad, precio_Unitario)
                                        VALUES (@id_Venta, @id_Producto, @cantidad, @precio)";
                        SqlCommand cmdDetalle = new SqlCommand(queryDetalle, conn, transaccion);
                        cmdDetalle.Parameters.AddWithValue("@id_Venta", idVentaGenerado);
                        cmdDetalle.Parameters.AddWithValue("@id_Producto", detalle.Id_Producto);
                        cmdDetalle.Parameters.AddWithValue("@cantidad", detalle.Cantidad);
                        cmdDetalle.Parameters.AddWithValue("@precio", detalle.Precio_Unitario);
                        cmdDetalle.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    MessageBox.Show("Error al registrar venta: " + ex.Message);
                    return false;
                }
            }
        }

    }
}
