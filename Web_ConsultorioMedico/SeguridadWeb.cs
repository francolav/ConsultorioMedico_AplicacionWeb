using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using Dominio;

namespace Web_ConsultorioMedico
{
    public static class SeguridadWeb
    {
        public const string SessionUsuario = "UsuarioAutenticado";

        public static Usuario UsuarioActual(HttpContext contexto)
        {
            return contexto == null || contexto.Session == null
                ? null
                : contexto.Session[SessionUsuario] as Usuario;
        }

        public static bool EsMedico(Usuario usuario)
        {
            return usuario != null && usuario.Rol != null && normalizar(usuario.Rol.Nombre) == "MEDICO";
        }

        public static bool EsAdministracion(Usuario usuario)
        {
            return usuario != null && usuario.Rol != null && normalizar(usuario.Rol.Nombre) == "ADMINISTRACION";
        }

        public static string PaginaInicio(Usuario usuario)
        {
            if (EsMedico(usuario)) return "~/ResumenMedicos.aspx";
            if (EsAdministracion(usuario)) return "~/ResumenAdministración.aspx";
            return "~/Login.aspx";
        }

        public static void CerrarSesion(HttpContext contexto)
        {
            if (contexto == null || contexto.Session == null) return;
            contexto.Session.Remove(SessionUsuario);
            contexto.Session.Clear();
            contexto.Session.Abandon();
        }

        public static void AsegurarAcceso(Page pagina)
        {
            if (pagina == null) throw new ArgumentNullException("pagina");

            HttpContext contexto = HttpContext.Current;
            string archivo = Path.GetFileName(contexto.Request.AppRelativeCurrentExecutionFilePath);
            if (string.Equals(archivo, "Login.aspx", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(archivo, "CambiarPassword.aspx", StringComparison.OrdinalIgnoreCase))
                return;

            Usuario usuario = UsuarioActual(contexto);
            if (usuario == null)
            {
                redirigir(contexto, "~/Login.aspx");
                return;
            }

            if (usuario.requiereCambioPassword)
            {
                redirigir(contexto, "~/Login.aspx");
                return;
            }

            if (!EsMedico(usuario) && !EsAdministracion(usuario))
            {
                CerrarSesion(contexto);
                redirigir(contexto, "~/Login.aspx");
                return;
            }

            bool paginaMedico = string.Equals(archivo, "Agenda.aspx", StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(archivo, "ResumenMedicos.aspx", StringComparison.OrdinalIgnoreCase);
            bool paginaAdministracion = esPaginaAdministracion(archivo);

            if ((paginaMedico && !EsMedico(usuario)) ||
                (paginaAdministracion && !EsAdministracion(usuario)))
                redirigir(contexto, PaginaInicio(usuario));
        }

        private static bool esPaginaAdministracion(string archivo)
        {
            return string.Equals(archivo, "ResumenAdministración.aspx", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(archivo, "GestionMedicos.aspx", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(archivo, "AltaMedicos.aspx", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(archivo, "Pacientes.aspx", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(archivo, "PacientesLista.aspx", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(archivo, "GestionTurno.aspx", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(archivo, "GestionObraSocial.aspx", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(archivo, "Recepcion.aspx", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(archivo, "Usuarios.aspx", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(archivo, "Default.aspx", StringComparison.OrdinalIgnoreCase);
        }

        private static void redirigir(HttpContext contexto, string destino)
        {
            contexto.Response.Redirect(destino, false);
            contexto.ApplicationInstance.CompleteRequest();
        }

        private static string normalizar(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) return string.Empty;
            string descompuesto = valor.Trim().Normalize(NormalizationForm.FormD);
            StringBuilder resultado = new StringBuilder(descompuesto.Length);
            foreach (char caracter in descompuesto)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(caracter) != UnicodeCategory.NonSpacingMark)
                    resultado.Append(caracter);
            }
            return resultado.ToString().Normalize(NormalizationForm.FormC).ToUpperInvariant();
        }
    }
}