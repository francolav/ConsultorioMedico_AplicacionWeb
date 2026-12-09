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
            string criterio = TxtBuscar.Text.Trim();
            if (string.IsNullOrWhiteSpace(criterio))
            {
                GvTurnos.DataSource = null;
                GvTurnos.DataBind();
                //lblResultadoTurnos.Text = "Ingresá un apellido o DNI para buscar turnos.";
                return;
            }

        }

        protected void BtnConsultarTurnos_Click(object sender, EventArgs e)
        {
            PnConsultarTurno.Style["display"] = PnConsultarTurno.Style["display"] == "grid" ? "none" : "grid";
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