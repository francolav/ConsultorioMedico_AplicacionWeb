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
        List<Medico> listaMedicos = new List<Medico>();

      

        protected void Page_Load(object sender, EventArgs e)
        {
            Master.ConfigurarEncabezado("Agenda del día", "Resumen de la jornada y gestión de turnos", "Consultar turno", "Nuevo turno");
            Master.ConfigurarAccionesEncabezado("~/GestionTurno.aspx", BtnConsultarTurnos_Click);

            if (!IsPostBack)
                PnConsultarTurno.Style["display"] = "none";

            MedicoNegocio negocio = new MedicoNegocio();

            List<Medico> listaMedicos = negocio.listarDeTurno(DateTime.Today);
            GvMedicosTurno.DataSource = listaMedicos;
            GvMedicosTurno.DataBind();
        }

        protected void BtnConsultarTurnos_Click(object sender, EventArgs e)
        {

            if (PnConsultarTurno.Style["display"] == "block")
            {
                PnConsultarTurno.Style["display"] = "none";
            }
            else
            {
                PnConsultarTurno.Style["display"] = "block";
            }

        }
    }
}