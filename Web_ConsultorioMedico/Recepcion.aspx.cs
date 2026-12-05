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
            if (!IsPostBack)
            {
                ((MasterPage)Master).ConfigurarEncabezado("Agenda del día", "Resumen de la jornada y gestión de turnos");
                PnConsultarTurno.Style["display"] = "none";
            }

            MedicoNegocio negocio = new MedicoNegocio();

            List<Medico> listaMedicos = negocio.listarDeTurno(DateTime.Today);
            GvMedicosTurno.DataSource = listaMedicos;
            GvMedicosTurno.DataBind();
        }

        protected void BtnNuevoTurno_Click(object sender, EventArgs e)
        {
            Response.Redirect("GestionTurno.aspx");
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