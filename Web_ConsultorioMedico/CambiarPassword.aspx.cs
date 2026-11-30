using System;
using Dominio;
using Negocio;
using Web_ConsultorioMedico;

namespace Interfaz_de_usuario
{
    public partial class CambiarPassword : System.Web.UI.Page
    {
        private readonly UsuariosNegocio usuariosNegocio = new UsuariosNegocio();
        protected void Page_Load(object sender, EventArgs e)
        {
            Usuario usuario = SeguridadWeb.UsuarioActual(Context);
            if (usuario == null) { Response.Redirect("~/Login.aspx", true); return; }
            if (!usuario.requiereCambioPassword) Response.Redirect(SeguridadWeb.PaginaInicio(usuario), true);
        }
        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            Usuario usuario = SeguridadWeb.UsuarioActual(Context);
            if (usuario == null || !usuario.requiereCambioPassword) { Response.Redirect("~/Login.aspx", true); return; }
            string password = txtNuevaPassword.Text;
            if (password.Length < 8) { mostrarError("La contraseña debe tener al menos 8 caracteres."); return; }
            if (!string.Equals(password, txtConfirmarPassword.Text, StringComparison.Ordinal)) { mostrarError("Las contraseñas no coinciden."); return; }
            bool actualizada = usuariosNegocio.completarPrimerAcceso(usuario.Username, UsuariosNegocio.PasswordTemporalInicial, password);
            if (!actualizada) { mostrarError("No se pudo actualizar la contraseña temporal. Iniciá sesión nuevamente e intentá otra vez."); return; }
            usuario = usuariosNegocio.autenticar(usuario.Username, password);
            if (usuario == null) throw new InvalidOperationException("La contraseña se actualizó, pero no se pudo validar la sesión.");
            Session[SeguridadWeb.SessionUsuario] = usuario;
            Response.Redirect(SeguridadWeb.PaginaInicio(usuario), true);
        }
        private void mostrarError(string mensaje) { lblError.Text = mensaje; lblError.Visible = true; }
    }
}