using System;
using System.Collections.Generic;
using Dominio;
using Negocio;

namespace Web_ConsultorioMedico
{
    public partial class Usuarios : System.Web.UI.Page
    {
        private readonly UsuariosNegocio usuariosNegocio = new UsuariosNegocio();
        private readonly MedicoNegocio medicoNegocio = new MedicoNegocio();

        protected void Page_Load(object sender, EventArgs e)
        {
            Master.ConfigurarEncabezado("Usuarios", "Restablecimiento de contraseñas", "Agregar administrador");
            Master.ConfigurarAccionesEncabezado(null, btnAgregarAdministrador_Click);
            Master.ConfigurarAccionBotonPrimario("Agregar Usuario", btnAgregarUsuario_Click);

            if (!IsPostBack)
            {
                cargarUsuarios();
                if (Session["AdministradorCreado"] != null)
                {
                    Session.Remove("AdministradorCreado");
                    mostrarResultado("Administrador creado. Su contraseña inicial es 1234 y deberá cambiarla al ingresar.", true);
                }
            }
        }

        private void cargarUsuarios()
        {
            List<Usuario> usuarios = usuariosNegocio.listar();
            gvUsuarios.DataSource = usuarios;
            gvUsuarios.DataBind();
        }

        protected void btnAgregarAdministrador_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AltaMedicos.aspx?tipo=administrador", true);
        }

        protected void btnAgregarUsuario_Click(object sender, EventArgs e)
        {
            pnlAgregarUsuario.Visible = true;
            cargarMedicosDisponibles();
        }

        private void cargarMedicosDisponibles()
        {
            List<Medico> medicos = medicoNegocio.listarSinUsuario();
            ddlMedicosDisponibles.DataSource = medicos;
            ddlMedicosDisponibles.DataTextField = "NombreCompleto";
            ddlMedicosDisponibles.DataValueField = "id";
            ddlMedicosDisponibles.DataBind();
            ddlMedicosDisponibles.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Seleccione un médico", ""));

            bool hayMedicosDisponibles = medicos.Count > 0;
            pnlMedicosDisponibles.Visible = hayMedicosDisponibles;
            pnlSinMedicosDisponibles.Visible = !hayMedicosDisponibles;
        }

        protected void btnCrearUsuario_Click(object sender, EventArgs e)
        {
            pnlAgregarUsuario.Visible = true;
            int idMedico;
            if (!int.TryParse(ddlMedicosDisponibles.SelectedValue, out idMedico) || idMedico <= 0)
            {
                mostrarResultado("Seleccioná un médico registrado.", false);
                cargarMedicosDisponibles();
                return;
            }

            string username = txtUsernameNuevo.Text.Trim();
            if (string.IsNullOrWhiteSpace(username) || !usuariosNegocio.usernameDisponible(username))
            {
                mostrarResultado("Ingresá un nombre de usuario disponible.", false);
                cargarMedicosDisponibles();
                return;
            }

            List<Medico> medicosDisponibles = medicoNegocio.listarSinUsuario();
            if (medicosDisponibles.Find(m => m.id == idMedico) == null)
            {
                mostrarResultado("El médico seleccionado ya tiene usuario o no está disponible.", false);
                cargarMedicosDisponibles();
                return;
            }

            usuariosNegocio.altaUsuarioMedico(idMedico, username, usuariosNegocio.obtenerIdRolMedico());
            mostrarResultado("Usuario creado correctamente. La contraseña inicial es 1234.", true);
            txtUsernameNuevo.Text = string.Empty;
            cargarMedicosDisponibles();
            cargarUsuarios();
        }

        private void mostrarResultado(string mensaje, bool exito)
        {
            lblResultado.Text = mensaje;
            lblResultado.CssClass = exito ? "form-exito" : "form-error";
            lblResultado.Visible = true;
        }

        protected void gvUsuarios_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Restablecer")
                return;

            int idUsuario;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out idUsuario))
                throw new InvalidOperationException("El identificador del usuario no es válido.");

            usuariosNegocio.restablecerPassword(idUsuario);
            lblResultado.Text = "Contraseña restablecida a 1234. El usuario deberá cambiarla al iniciar sesión.";
            lblResultado.CssClass = "form-exito";
            lblResultado.Visible = true;
            cargarUsuarios();
        }
    }
}
