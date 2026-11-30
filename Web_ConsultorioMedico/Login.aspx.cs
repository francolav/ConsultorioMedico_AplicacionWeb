using System;
using Dominio;
using Negocio;
using Web_ConsultorioMedico;

namespace Interfaz_de_usuario
{
    public partial class Login : System.Web.UI.Page
    {
        private readonly UsuariosNegocio usuariosNegocio = new UsuariosNegocio();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Usuario usuario = SeguridadWeb.UsuarioActual(Context);
                if (usuario != null && !usuario.requiereCambioPassword)
                    Response.Redirect(SeguridadWeb.PaginaInicio(usuario), true);
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            Usuario usuario = usuariosNegocio.autenticar(txtUsuario.Text, txtPassword.Text);
            if (usuario == null)
            {
                mostrarMensaje("Usuario o contraseña incorrectos.");
                return;
            }

            if (usuario.Rol == null || (!SeguridadWeb.EsMedico(usuario) && !SeguridadWeb.EsAdministracion(usuario)))
            {
                mostrarMensaje("El rol de esta cuenta no tiene acceso a la aplicación.");
                return;
            }

            if (usuario.requiereCambioPassword)
            {
                txtPrimerUsuario.Text = usuario.Username;
                txtClaveTemporal.Text = txtPassword.Text;
                pnlPrimerAcceso.Style["display"] = "block";
                mostrarMensaje("Debés crear una nueva contraseña antes de continuar.");
                return;
            }

            Session[SeguridadWeb.SessionUsuario] = usuario;
            Response.Redirect(SeguridadWeb.PaginaInicio(usuario), true);
        }

        protected void btnPrimerAcceso_Click(object sender, EventArgs e)
        {
            if (txtNuevaPassword.Text.Length < 8)
            {
                pnlPrimerAcceso.Style["display"] = "block";
                mostrarMensaje("La nueva contraseña debe tener al menos 8 caracteres.");
                return;
            }

            if (!string.Equals(txtNuevaPassword.Text, txtConfirmarPassword.Text, StringComparison.Ordinal))
            {
                pnlPrimerAcceso.Style["display"] = "block";
                mostrarMensaje("Las contraseñas no coinciden.");
                return;
            }

            bool actualizada = usuariosNegocio.completarPrimerAcceso(txtPrimerUsuario.Text, txtClaveTemporal.Text, txtNuevaPassword.Text);
            if (!actualizada)
            {
                pnlPrimerAcceso.Style["display"] = "block";
                mostrarMensaje("No se pudo activar la cuenta. Verificá el usuario y la clave temporal 1234.");
                return;
            }

            Usuario usuario = usuariosNegocio.autenticar(txtPrimerUsuario.Text, txtNuevaPassword.Text);
            if (usuario == null)
                throw new InvalidOperationException("La contraseña se actualizó, pero no se pudo validar la sesión.");

            Session[SeguridadWeb.SessionUsuario] = usuario;
            Response.Redirect(SeguridadWeb.PaginaInicio(usuario), true);
        }

        private void mostrarMensaje(string mensaje)
        {
            lblLoginMensaje.Text = mensaje;
            lblLoginMensaje.Visible = true;
        }
    }
}