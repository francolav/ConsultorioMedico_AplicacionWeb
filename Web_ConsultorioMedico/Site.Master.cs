using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Interfaz_de_usuario
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        public void ConfigurarEncabezado(string titulo, string subtitulo, string textoSecundario = null, string textoPrimario = null)
        {
            litPageTitle.Text = titulo;
            litPaginaActual.Text = titulo; 
            litPageSubtitle.Text = subtitulo;

            if (!string.IsNullOrEmpty(textoSecundario))
            {
                litBtnSecundario.Text = textoSecundario;
                btnSecundario.Visible = true;
            }
            else
            {
                btnSecundario.Visible = false;
            }

            if (!string.IsNullOrEmpty(textoPrimario))
            {
                litBtnPrimario.Text = textoPrimario;
                btnPrimario.Visible = true;
            }
            else
            {
                btnPrimario.Visible = false;
            }
        }
        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
            Web_ConsultorioMedico.SeguridadWeb.AsegurarAcceso(Page);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Dominio.Usuario usuario = Web_ConsultorioMedico.SeguridadWeb.UsuarioActual(Context);
            if (usuario == null) return;

            lblNombreUsuario.Text = usuario.Username;
            lblRolUsuario.Text = usuario.Rol.Nombre;
            litIniciales.Text = usuario.Username.Length > 0 ? usuario.Username.Substring(0, 1).ToUpperInvariant() : "U";

            bool esMedico = Web_ConsultorioMedico.SeguridadWeb.EsMedico(usuario);
            establecerVisibilidad("navAdminResumen", !esMedico);
            establecerVisibilidad("navAdminAgenda", !esMedico);
            establecerVisibilidad("navPacientes", !esMedico);
            establecerVisibilidad("navProfesionales", !esMedico);
            establecerVisibilidad("navUsuarios", !esMedico);
            establecerVisibilidad("navMedicoResumen", esMedico);
            establecerVisibilidad("navMedicoAgenda", esMedico);
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Web_ConsultorioMedico.SeguridadWeb.CerrarSesion(Context);
            Response.Redirect("~/Login.aspx", true);
        }

        private void establecerVisibilidad(string idControl, bool visible)
        {
            Control control = buscarControl(this, idControl);
            if (control != null) control.Visible = visible;
        }

        private Control buscarControl(Control raiz, string idControl)
        {
            if (raiz.ID == idControl) return raiz;
            foreach (Control hijo in raiz.Controls)
            {
                Control encontrado = buscarControl(hijo, idControl);
                if (encontrado != null) return encontrado;
            }
            return null;
        }
    }
}