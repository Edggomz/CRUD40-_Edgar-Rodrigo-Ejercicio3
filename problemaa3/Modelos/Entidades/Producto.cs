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
    public class Producto
    {
        private int id_Producto;
        private string nombre;
        private string descripcion;
        private decimal precio;
        private string unidad;
        private bool estado;
        private int id_Proveedor;

        public int Id_Producto { get => id_Producto; set => id_Producto = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Descripcion { get => descripcion; set => descripcion = value; }
        public decimal Precio { get => precio; set => precio = value; }
        public string Unidad { get => unidad; set => unidad = value; }
        public bool Estado { get => estado; set => estado = value; }
        public int Id_Proveedor { get => id_Proveedor; set => id_Proveedor = value; }

        public bool RegistrarProducto()
        {
            using (SqlConnection conn = Conexion.Conexion.conectar())
            {
                string query = @"INSERT INTO producto (nombre, descripcion, precio, unidad, estado, id_Proveedor)
                             VALUES (@nombre, @descripcion, @precio, @unidad, @estado, @id_Proveedor)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", Nombre);
                    cmd.Parameters.AddWithValue("@descripcion", Descripcion);
                    cmd.Parameters.AddWithValue("@precio", Precio);
                    cmd.Parameters.AddWithValue("@unidad", Unidad);
                    cmd.Parameters.AddWithValue("@estado", Estado);
                    cmd.Parameters.AddWithValue("@id_Proveedor", Id_Proveedor);

                    conn.Open();
                    return cmd.ExecuteNonQuery() == 1;
                }
            }
        }

        public bool EditarProducto()
        {
            using (SqlConnection conn = Conexion.Conexion.conectar())
            {
                string query = @"UPDATE producto SET nombre = @nombre, descripcion = @descripcion, precio = @precio,
                             unidad = @unidad, estado = @estado, id_Proveedor = @id_Proveedor
                             WHERE id_Producto = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", Nombre);
                    cmd.Parameters.AddWithValue("@descripcion", Descripcion);
                    cmd.Parameters.AddWithValue("@precio", Precio);
                    cmd.Parameters.AddWithValue("@unidad", Unidad);
                    cmd.Parameters.AddWithValue("@estado", Estado);
                    cmd.Parameters.AddWithValue("@id_Proveedor", Id_Proveedor);
                    cmd.Parameters.AddWithValue("@id", Id_Producto);

                    conn.Open();
                    return cmd.ExecuteNonQuery() == 1;
                }
            }
        }

        public bool EliminarProducto()
        {
            using (SqlConnection conn = Conexion.Conexion.conectar())
            {
                conn.Open();

                string checkInventario = "SELECT COUNT(*) FROM movimiento_Inventario WHERE id_Producto = @id";
                using (SqlCommand cmdCheck1 = new SqlCommand(checkInventario, conn))
                {
                    cmdCheck1.Parameters.AddWithValue("@id", Id_Producto);
                    int count1 = Convert.ToInt32(cmdCheck1.ExecuteScalar());
                    if (count1 > 0)
                    {
                        MessageBox.Show("No se puede eliminar el producto porque tiene movimientos registrados.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
                string checkVenta = "SELECT COUNT(*) FROM detalle_Venta WHERE id_Producto = @id";
                using (SqlCommand cmdCheck2 = new SqlCommand(checkVenta, conn))
                {
                    cmdCheck2.Parameters.AddWithValue("@id", Id_Producto);
                    int count2 = Convert.ToInt32(cmdCheck2.ExecuteScalar());
                    if (count2 > 0)
                    {
                        MessageBox.Show("No se puede eliminar el producto porque ha sido vendido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
                string query = "DELETE FROM producto WHERE id_Producto = @id";
                using (SqlCommand cmdDelete = new SqlCommand(query, conn))
                {
                    cmdDelete.Parameters.AddWithValue("@id", Id_Producto);
                    return cmdDelete.ExecuteNonQuery() == 1;
                }
            }
        }


        public bool CambiarEstado(bool nuevoEstado)
        {
            using (SqlConnection conn = Conexion.Conexion.conectar())
            {
                string query = "UPDATE producto SET estado = @estado WHERE id_Producto = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@estado", nuevoEstado);
                    cmd.Parameters.AddWithValue("@id", Id_Producto);
                    conn.Open();
                    return cmd.ExecuteNonQuery() == 1;
                }
            }
        }

        public static List<Producto> ConsultarTodos()
        {
            List<Producto> lista = new List<Producto>();
            using (SqlConnection conn = Conexion.Conexion.conectar())
            {
                string query = "SELECT * FROM producto";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Producto
                            {
                                Id_Producto = Convert.ToInt32(reader["id_Producto"]),
                                Nombre = reader["nombre"].ToString(),
                                Descripcion = reader["descripcion"].ToString(),
                                Precio = Convert.ToDecimal(reader["precio"]),
                                Unidad = reader["unidad"].ToString(),
                                Estado = Convert.ToBoolean(reader["estado"]),
                                Id_Proveedor = Convert.ToInt32(reader["id_Proveedor"])
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public static List<Producto> ConsultarActivos()
        {
            List<Producto> lista = new List<Producto>();
            using (SqlConnection conn = Conexion.Conexion.conectar())
            {
                string query = "SELECT * FROM producto WHERE estado = 1";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Producto
                            {
                                Id_Producto = Convert.ToInt32(reader["id_Producto"]),
                                Nombre = reader["nombre"].ToString(),
                                Descripcion = reader["descripcion"].ToString(),
                                Precio = Convert.ToDecimal(reader["precio"]),
                                Unidad = reader["unidad"].ToString(),
                                Estado = Convert.ToBoolean(reader["estado"]),
                                Id_Proveedor = Convert.ToInt32(reader["id_Proveedor"])
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public static DataTable BuscarProducto(string busqueda)
        {
            using (SqlConnection conn = Conexion.Conexion.conectar())
            {
                string query = @"SELECT id_Producto, nombre, descripcion, precio, unidad, id_Proveedor
                             FROM producto WHERE nombre LIKE @busqueda";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@busqueda", "%" + busqueda + "%");
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public static DataTable CargarProductos()
        {
            using (SqlConnection conn = Conexion.Conexion.conectar())
            {
                string query = @"SELECT p.id_Producto, p.nombre, p.descripcion, p.precio, p.unidad, p.estado, pr.nombre_Proveedor
                             FROM producto p JOIN proveedor pr ON p.id_Proveedor = pr.id_Proveedor";
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    DataTable tabla = new DataTable();
                    adapter.Fill(tabla);
                    return tabla;
                }
            }


        }
    }
}
