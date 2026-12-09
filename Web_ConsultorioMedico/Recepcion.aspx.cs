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
    public partial class Recepcion : System.Web.UI.Page
    {
        private readonly MedicoNegocio medicoNegocio = new MedicoNegocio();
        private readonly TurnoNegocio turnoNegocio = new TurnoNegocio();

        protected void Page_Load(object sender, EventArgs e)
        {
            Master.ConfigurarEncabezado("Agenda del día", "Médicos de turno y consulta de turnos", "Consultar turno", "Nuevo turno");
            Master.ConfigurarAccionesEncabezado("~/GestionTurno.aspx", BtnConsultarTurnos_Click);

            if (!IsPostBack)
            {
                PnConsultarTurno.Style["display"] = "none";
                CargarMedicosDeTurno();
            }
        }

        protected void BtnBuscar_Click(object sender, EventArgs e)
        {
            PnConsultarTurno.Style["display"] = "grid";
            BuscarTurnos();
        }

        protected void BtnConsultarTurnos_Click(object sender, EventArgs e)
        {
            PnConsultarTurno.Style["display"] = PnConsultarTurno.Style["display"] == "grid" ? "none" : "grid";
        }

        protected void GvTurnos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int idTurno;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out idTurno))
                throw new InvalidOperationException("El turno seleccionado no es válido.");

            if (e.CommandName == "Cancelar")
            {
                bool cancelado = turnoNegocio.cancelarTurno(idTurno, DateTime.Today);
                BuscarTurnos();
                lblResultadoTurnos.Text = cancelado
                    ? "El turno se canceló correctamente."
                    : "No se pudo cancelar: el turno ya no está activo o corresponde a una fecha pasada.";
            }
            else if (e.CommandName == "Reprogramar")
            {
                ViewState["IdTurnoReprogramar"] = idTurno;
                txtNuevaFecha.Text = string.Empty;
                txtNuevaHora.Text = string.Empty;
                lblErrorReprogramar.Visible = false;
                pnlReprogramarTurno.Visible = true;
            }
        }

        protected void btnCancelarReprogramacion_Click(object sender, EventArgs e)
        {
            pnlReprogramarTurno.Visible = false;
        }

        protected void btnConfirmarReprogramacion_Click(object sender, EventArgs e)
        {
            DateTime nuevaFecha;
            TimeSpan nuevaHora;
            if (ViewState["IdTurnoReprogramar"] == null
                || !DateTime.TryParseExact(txtNuevaFecha.Text, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out nuevaFecha)
                || !TimeSpan.TryParseExact(txtNuevaHora.Text, @"hh\:mm", System.Globalization.CultureInfo.InvariantCulture, out nuevaHora))
            {
                MostrarErrorReprogramacion("Ingresá una fecha y hora válidas.");
                return;
            }

            int idTurno = Convert.ToInt32(ViewState["IdTurnoReprogramar"]);
            bool reprogramado = turnoNegocio.reprogramarTurno(idTurno, nuevaFecha, nuevaHora, DateTime.Today);
            if (!reprogramado)
            {
                MostrarErrorReprogramacion("No se pudo reprogramar. Verificá que la fecha y hora estén dentro de la agenda del médico y que el horario esté disponible.");
                return;
            }

            pnlReprogramarTurno.Visible = false;
            ViewState.Remove("IdTurnoReprogramar");
            BuscarTurnos();
            lblResultadoTurnos.Text = "El turno se reprogramó correctamente.";
        }

        private void MostrarErrorReprogramacion(string mensaje)
        {
            lblErrorReprogramar.Text = mensaje;
            lblErrorReprogramar.Visible = true;
            pnlReprogramarTurno.Visible = true;
        }

        private void BuscarTurnos()
        {
            string criterio = TxtBuscar.Text.Trim();
            if (string.IsNullOrWhiteSpace(criterio))
            {
                GvTurnos.DataSource = null;
                GvTurnos.DataBind();
                lblResultadoTurnos.Text = "Ingresá un apellido o DNI para buscar turnos.";
                return;
            }

            List<Turno> turnos = turnoNegocio.buscarDesdeFechaPorPaciente(criterio, DdlBuscarPor.SelectedValue, DateTime.Today);
            CargarTurnos(turnos);
            lblResultadoTurnos.Text = turnos.Count == 0
                ? "No se encontraron turnos desde hoy en adelante para el criterio ingresado."
                : "Turnos encontrados desde hoy: " + turnos.Count + ".";
        }

        private void CargarMedicosDeTurno()
        {
            List<Medico> medicos = medicoNegocio.listarDeTurno(DateTime.Today);
            GvMedicosTurno.DataSource = medicos.Select(m => new
            {
                m.Id,
                m.NombreCompleto,
                Especialidades = m.NombresEspecialidades == null ? string.Empty : string.Join(", ", m.NombresEspecialidades),
                m.HorarioTurno
            }).ToList();
            GvMedicosTurno.DataBind();
        }

        private void CargarTurnos(List<Turno> turnos)
        {
            GvTurnos.DataSource = turnos;
            GvTurnos.DataBind();
        }
    }
}