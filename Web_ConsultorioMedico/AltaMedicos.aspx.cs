using Dominio;
using Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace Web_ConsultorioMedico
{
    public partial class AltaMedicos : System.Web.UI.Page
    {
        MedicoNegocio mediconegocio = new MedicoNegocio();
        List<Medico> listaMedicos = new List<Medico>();
        EspecialidadNegocio especialidadNegocio = new EspecialidadNegocio();
        List<Especialidad> listaEspecialidades = new List<Especialidad>();

        Medico medicoEncontrado = new Medico();
        private readonly UsuariosNegocio usuariosNegocio = new UsuariosNegocio();

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                bool modoAdministrador = EsModoAltaAdministrador();
                Master.ConfigurarEncabezado(modoAdministrador ? "Alta de administrador" : "Médicos", modoAdministrador ? "Crear una cuenta de administrador" : "Alta, baja y modificación de médicos");
                litTituloFormulario.Text = modoAdministrador ? "Alta de administrador" : "Gestión de Médicos";
                configurarFormulario(modoAdministrador);

                if (!IsPostBack)
                {
                    Session["MedicoEncontrado"] = null;
                    CheckBoxCrearUsuario.Checked = false;

                    if (!modoAdministrador)
                    {
                        listaEspecialidades = especialidadNegocio.listar();
                        DdlEspecialidad.DataSource = listaEspecialidades;
                        DdlEspecialidad.DataTextField = "Nombre";
                        DdlEspecialidad.DataValueField = "Id";
                        DdlEspecialidad.DataBind();
                    }

                    if (!modoAdministrador && Request.QueryString["id"] != null)
                    {
                        int id = int.Parse(Request.QueryString["id"]);
                        medicoEncontrado = mediconegocio.listar().Find(m => m.id == id);
                        if (medicoEncontrado != null)
                        {
                            cargarCampos(medicoEncontrado);
                            PnlCrearUsuario.Visible = false;
                            PnlUsuarioMedico.Visible = false;
                            Session["MedicoEncontrado"] = medicoEncontrado;
                            BtnGuardar.Text = medicoEncontrado.Eliminado ? "Reactivar y Modificar" : "Modificar";
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        protected void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (EsModoAltaAdministrador())
            {
                crearAdministrador();
                return;
            }

            if (!validarFormulario())
                return;

            medicoEncontrado = (Medico)Session["MedicoEncontrado"];
            if (medicoEncontrado != null)
            {
                copiarCampos(medicoEncontrado);
                if (medicoEncontrado.Eliminado)
                    mediconegocio.reactivar(medicoEncontrado.id);
                mediconegocio.modificar(medicoEncontrado);
                Response.Redirect("GestionMedicos.aspx");
            }
            else
            {
                bool crearUsuario = CheckBoxCrearUsuario.Checked;
                if (crearUsuario && !validarDisponibilidadUsername())
                    return;

                Medico nuevoMedico = new Medico();
                copiarCampos(nuevoMedico);
                mediconegocio.agregar(nuevoMedico);
                if (crearUsuario)
                    usuariosNegocio.altaUsuarioMedico(nuevoMedico.id, TxUsername.Text.Trim(), usuariosNegocio.obtenerIdRolMedico());
                Response.Redirect("GestionMedicos.aspx");
            }
        }

        private bool EsModoAltaAdministrador()
        {
            return string.Equals(Request.QueryString["tipo"], "administrador", StringComparison.OrdinalIgnoreCase);
        }

        private void configurarFormulario(bool modoAdministrador)
        {
            PnlDatosDni.Visible = !modoAdministrador;
            PnlDatosMatricula.Visible = !modoAdministrador;
            PnlDatosTelefonoAlternativo.Visible = !modoAdministrador;
            PnlDatosEspecialidad.Visible = !modoAdministrador;
            PnlCrearUsuario.Visible = !modoAdministrador;
            PnlUsuarioMedico.Visible = modoAdministrador;
            PnlConfirmarPasswordAdministrador.Visible = modoAdministrador;

            if (modoAdministrador)
            {
                LbUsername.Text = "Nombre de usuario del administrador:";
                BtnGuardar.Text = "Crear administrador";
                LbDisponibilidadUsername.Text = string.Empty;
            }
        }

        private void crearAdministrador()
        {
            string username = TxUsername.Text.Trim();
            string nombre = TxNombre.Text.Trim();
            string apellido = TxApellido.Text.Trim();
            string email = TxEmail.Text.Trim();
            string telefono = TxTelefono.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido) || string.IsNullOrWhiteSpace(username))
            {
                mostrarErrorAdministrador("Completá nombre, apellido y nombre de usuario.");
                return;
            }
            if (nombre.Length > 50 || apellido.Length > 50 || username.Length > 50 || email.Length > 254 || telefono.Length > 50)
            {
                mostrarErrorAdministrador("Nombre, apellido, usuario o contacto superan el largo permitido.");
                return;
            }
            if (!string.IsNullOrWhiteSpace(email))
            {
                try
                {
                    new System.Net.Mail.MailAddress(email);
                }
                catch (FormatException)
                {
                    mostrarErrorAdministrador("Ingresá un correo electrónico válido.");
                    return;
                }
            }
            if (!usuariosNegocio.usernameDisponible(username))
            {
                mostrarErrorAdministrador("Ese nombre de usuario ya está en uso. Elegí otro.");
                return;
            }

            Usuario administradorActual = SeguridadWeb.UsuarioActual(Context);
            if (administradorActual == null || administradorActual.IdUsuario <= 0 || SeguridadWeb.CategoriaRol(administradorActual.Rol == null ? null : administradorActual.Rol.Nombre) != "Administracion")
            {
                Response.Redirect("~/Login.aspx", true);
                return;
            }

            bool creado = usuariosNegocio.altaUsuarioAdministrador(
                administradorActual.IdUsuario,
                TxPasswordAdministrador.Text,
                username,
                nombre,
                apellido,
                email,
                telefono);
            TxPasswordAdministrador.Text = string.Empty;
            if (!creado)
            {
                mostrarErrorAdministrador("La contraseña ingresada no es correcta o la cuenta actual ya no tiene permisos de administrador.");
                return;
            }

            Session["AdministradorCreado"] = true;
            Response.Redirect("~/Usuarios.aspx", true);
        }

        private void mostrarErrorAdministrador(string mensaje)
        {
            LbDisponibilidadUsername.CssClass = "form-error";
            LbDisponibilidadUsername.Text = mensaje;
        }

        private bool validarFormulario()
        {
            if (string.IsNullOrWhiteSpace(TxDniMedico.Text) || string.IsNullOrWhiteSpace(TxNombre.Text) ||
                string.IsNullOrWhiteSpace(TxApellido.Text) || string.IsNullOrWhiteSpace(TxTelefono.Text) ||
                string.IsNullOrWhiteSpace(TxMatricula.Text) || string.IsNullOrWhiteSpace(DdlEspecialidad.SelectedValue))
            {
                MostrarMensaje("Complete DNI, nombre, apellido, teléfono, matrícula y especialidad.");
                return false;
            }
            return true;
        }

        private bool validarDisponibilidadUsername()
        {
            string username = TxUsername.Text.Trim();
            if (string.IsNullOrWhiteSpace(username))
            {
                LbDisponibilidadUsername.CssClass = "form-error";
                LbDisponibilidadUsername.Text = "Ingresá un nombre de usuario.";
                return false;
            }

            if (!usuariosNegocio.usernameDisponible(username))
            {
                LbDisponibilidadUsername.CssClass = "form-error";
                LbDisponibilidadUsername.Text = "Ese nombre de usuario ya está en uso. Elegí otro.";
                return false;
            }

            LbDisponibilidadUsername.CssClass = "form-exito";
            LbDisponibilidadUsername.Text = "El nombre de usuario está disponible.";
            return true;
        }

        protected void CheckBoxCrearUsuario_CheckedChanged(object sender, EventArgs e)
        {
            PnlUsuarioMedico.Visible = CheckBoxCrearUsuario.Checked;
        }

        protected void TxUsername_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxUsername.Text))
            {
                LbDisponibilidadUsername.CssClass = "form-ayuda";
                LbDisponibilidadUsername.Text = string.Empty;
                return;
            }

            validarDisponibilidadUsername();
        }

        private void copiarCampos(Medico medico)
        {
            medico.Nombre = TxNombre.Text.Trim();
            medico.Apellido = TxApellido.Text.Trim();
            medico.Dni = TxDniMedico.Text.Trim();
            medico.Telefono = TxTelefono.Text.Trim();
            medico.TelefonoAlternativo = TxTelefonoAlternativo.Text.Trim();
            medico.Email = TxEmail.Text.Trim();
            medico.Matricula = TxMatricula.Text.Trim();
            medico.IdEspecialidades = new List<int> { int.Parse(DdlEspecialidad.SelectedValue) };
        }

        private void cargarCampos(Medico medico)
        {
            TxDniMedico.Text = medico.Dni;
            TxNombre.Text = medico.Nombre;
            TxApellido.Text = medico.Apellido;
            TxTelefono.Text = medico.Telefono;
            TxTelefonoAlternativo.Text = medico.TelefonoAlternativo;
            TxEmail.Text = medico.Email;
            TxMatricula.Text = medico.Matricula;
            if (medico.IdEspecialidades != null && medico.IdEspecialidades.Count > 0)
                DdlEspecialidad.SelectedValue = medico.IdEspecialidades[0].ToString();
        }

        private void MostrarMensaje(string mensaje)
        {
            string script = "alert(" + System.Web.HttpUtility.JavaScriptStringEncode(mensaje, true) + ");";
            ScriptManager.RegisterStartupScript(this, GetType(), "mensaje", script, true);
        }

        protected void BtnVolver_Click(object sender, EventArgs e)
        {
            Response.Redirect(EsModoAltaAdministrador() ? "Usuarios.aspx" : "GestionMedicos.aspx");
        }

        protected void TxDniMedico_TextChange(object sender, EventArgs e)
        {

            if (TxDniMedico.Text != "")
            {
                try
                {

                    List<Medico> listaMedicos = new List<Medico>();
                    listaMedicos = mediconegocio.listar();
                    string dni = TxDniMedico.Text;
                    medicoEncontrado = listaMedicos.Find(m => m.Dni == dni);
                    if (medicoEncontrado != null)
                    {
                        cargarCampos(medicoEncontrado);
                        PnlCrearUsuario.Visible = false;
                        PnlUsuarioMedico.Visible = false;
                        Session["MedicoEncontrado"] = medicoEncontrado;
                        BtnGuardar.Text = medicoEncontrado.Eliminado ? "Reactivar y Modificar" : "Modificar";
                    }
                    else
                    {
                        PnlCrearUsuario.Visible = true;
                        PnlUsuarioMedico.Visible = CheckBoxCrearUsuario.Checked;
                        TxUsername.Text = string.Empty;
                        LbDisponibilidadUsername.Text = string.Empty;
                        LbDisponibilidadUsername.CssClass = "form-ayuda";
                        TxNombre.Text = "";
                        TxApellido.Text = "";
                        TxMatricula.Text = "";
                        TxTelefono.Text = "";
                        TxTelefonoAlternativo.Text = "";
                        TxEmail.Text = "";
                        TxNombre.ReadOnly = false;
                        TxApellido.ReadOnly = false;
                        TxMatricula.ReadOnly = false;
                        TxTelefono.ReadOnly = false;
                        TxEmail.ReadOnly = false;
                        DdlEspecialidad.SelectedValue = "";
                        DdlEspecialidad.Enabled = true;
                        Session["MedicoEncontrado"] = null;
                        BtnGuardar.Text = "Guardar Nuevo";
                    }
                }

                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

    }
}