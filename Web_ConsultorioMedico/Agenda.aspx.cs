using System;
using System.Collections.Generic;
using Dominio;
using Negocio;

namespace Web_ConsultorioMedico
{
    public partial class Agenda : System.Web.UI.Page
    {
        private readonly MedicoNegocio medicoNegocio = new MedicoNegocio();
        private readonly TurnoNegocio turnoNegocio = new TurnoNegocio();
        private int idMedicoActual;

        protected void Page_Load(object sender, EventArgs e)
        {
            Master.ConfigurarEncabezado("Agenda", "Tus turnos de hoy y próximos");
            Usuario usuario = SeguridadWeb.UsuarioActual(Context);
            idMedicoActual = medicoNegocio.obtenerIdPorUsuario(usuario.IdUsuario);

            if (idMedicoActual == 0)
            {
                lblMensaje.Text = "La cuenta no está asociada a un médico activo.";
                lblMensaje.Visible = true;
                gvAgenda.Visible = false;
                return;
            }

            if (!IsPostBack)
            {
                gvAgenda.DataSource = turnoNegocio.listarDesdeFechaPorMedico(idMedicoActual, DateTime.Today);
                gvAgenda.DataBind();
            }
        }

        protected void gvAgenda_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName != "VerHistoria")
                return;

            int idTurno;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out idTurno))
                throw new InvalidOperationException("El turno seleccionado no es válido.");

            List<Turno> turnos = turnoNegocio.listarDesdeFechaPorMedico(idMedicoActual, DateTime.Today);
            Turno turnoSeleccionado = turnos.Find(t => t.Id == idTurno);
            if (turnoSeleccionado == null)
            {
                pnlDetallePaciente.Visible = false;
                lblEstadoConsulta.Text = "El turno seleccionado ya no está disponible.";
                return;
            }

            ViewState["IdTurnoSeleccionado"] = turnoSeleccionado.Id;
            lblNombrePaciente.Text = turnoSeleccionado.PacienteNombre;
            lblApellidoPaciente.Text = turnoSeleccionado.PacienteApellido;
            lblEdadPaciente.Text = CalcularEdad(turnoSeleccionado.PacienteFechaNacimiento).ToString();
            lblTelefonoPaciente.Text = string.IsNullOrWhiteSpace(turnoSeleccionado.PacienteTelefono) ? "No informado" : turnoSeleccionado.PacienteTelefono;
            lblEmailPaciente.Text = string.IsNullOrWhiteSpace(turnoSeleccionado.PacienteEmail) ? "No informado" : turnoSeleccionado.PacienteEmail;
            gvHistorialPaciente.DataSource = turnoNegocio.listarHistorialPaciente(turnoSeleccionado.IdPaciente);
            gvHistorialPaciente.DataBind();
            txtDetalleConsulta.Text = string.Empty;
            lblEstadoConsulta.Text = string.Empty;
            pnlDetallePaciente.Visible = true;
        }

        protected void btnGuardarConsulta_Click(object sender, EventArgs e)
        {
            if (ViewState["IdTurnoSeleccionado"] == null)
            {
                lblEstadoConsulta.Text = "Seleccioná un turno antes de guardar la consulta.";
                return;
            }

            string detalle = txtDetalleConsulta.Text.Trim();
            if (string.IsNullOrWhiteSpace(detalle))
            {
                lblEstadoConsulta.Text = "Ingresá el detalle de la consulta.";
                return;
            }

            if (detalle.Length > 200)
            {
                lblEstadoConsulta.Text = "El detalle no puede superar los 200 caracteres.";
                return;
            }

            int idTurno = Convert.ToInt32(ViewState["IdTurnoSeleccionado"]);
            bool guardado = turnoNegocio.registrarConsulta(idTurno, idMedicoActual, DateTime.Today, detalle);
            if (!guardado)
            {
                lblEstadoConsulta.Text = "No se pudo guardar: el turno no pertenece a tu agenda de hoy o ya no está reservado.";
                return;
            }

            txtDetalleConsulta.Text = string.Empty;
            ViewState.Remove("IdTurnoSeleccionado");
            pnlDetallePaciente.Visible = false;
            lblEstadoConsulta.Text = "Consulta guardada en la historia médica.";
        }

        private static int CalcularEdad(DateTime fechaNacimiento)
        {
            DateTime hoy = DateTime.Today;
            int edad = hoy.Year - fechaNacimiento.Year;
            if (fechaNacimiento.Date > hoy.AddYears(-edad))
                edad--;
            return edad;
        }
    }
}
