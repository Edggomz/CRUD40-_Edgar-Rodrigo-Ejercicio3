using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modelos.Entidades
{
    public static class Sesion
    {

        public static int IdUsuarioActivo { get; private set; }
        public static string NombreUsuarioActivo { get; private set; }
        public static string RolUsuarioActivo { get; private set; }
        public static void IniciarSesion(int idUsuario, string nombreUsuario, string rol)
        {
            IdUsuarioActivo = idUsuario;
            NombreUsuarioActivo = nombreUsuario;
            RolUsuarioActivo = rol?.Trim();
        }

        public static void CerrarSesion()
        {
            IdUsuarioActivo = 0;
            NombreUsuarioActivo = null;
            RolUsuarioActivo = null;
        }


        public static bool SesionActiva()
        {
            return IdUsuarioActivo > 0 && !string.IsNullOrEmpty(RolUsuarioActivo);
        }

        public static bool EsAdministrador()
        {
            return string.Equals(RolUsuarioActivo, "Administrador", StringComparison.OrdinalIgnoreCase);
        }

        public static bool EsVendedor()
        {
            return string.Equals(RolUsuarioActivo, "Vendedor", StringComparison.OrdinalIgnoreCase);
        }

        public static bool EsAlmacenista()
        {
            return string.Equals(RolUsuarioActivo, "Almacenista", StringComparison.OrdinalIgnoreCase);
        }
        public static string ObtenerDescripcionSesion()
        {
            if (!SesionActiva())
                return "No hay sesión activa.";

            return $"Usuario: {NombreUsuarioActivo} | Rol: {RolUsuarioActivo}";
        }
    }
}
