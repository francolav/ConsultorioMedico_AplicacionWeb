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
    public partial class GestionMedicos : System.Web.UI.Page
    {
        private readonly MedicoNegocio medicoNegocio = new MedicoNegocio();
        private readonly TurnoNegocio turnoNegocio = new TurnoNegocio();
        protected void Page_Load(object sender, EventArgs e)
        {
            Master.ConfigurarEncabezado("Médicos", "Alta, baja y modificación de médicos", null, "Agregar Médico");
            Master.ConfigurarAccionesEncabezado("~/AltaMedicos.aspx", null);

            if (!IsPostBack)
            {
                cargarMedicos();
                CargarMedicosParaModificar();
            }
        }

        private void CargarMedicosParaModificar()
        {
            List<Medico> medicos = medicoNegocio.listarActivos();
            ddlMedicoModificar.DataSource = medicos;
            ddlMedicoModificar.DataTextField = "NombreCompleto";
            ddlMedicoModificar.DataValueField = "Id";
            ddlMedicoModificar.DataBind();
            ddlMedicoModificar.Items.Insert(0, new ListItem("Seleccioná un médico...", string.Empty));
        }

        private void cargarMedicos()
        {
            List<Medico> medicos = medicoNegocio.listarActivos();
            GvMedicos.DataSource = medicos.Select(m => new
            {
                m.Id,
                m.NombreCompleto,
                m.Dni,
                m.Matricula,
                Especialidades = m.NombresEspecialidades == null ? string.Empty : string.Join(", ", m.NombresEspecialidades)
            }).ToList();
            GvMedicos.DataBind();
        }

        protected void btnModificarMedico_Click(object sender, EventArgs e)
        {
            lblErrorSeleccionMedico.Visible = false;
            pnlSeleccionarMedico.Visible = true;
        }

        protected void btnCancelarSeleccionMedico_Click(object sender, EventArgs e)
        {
            pnlSeleccionarMedico.Visible = false;
        }

        protected void btnConfirmarSeleccionMedico_Click(object sender, EventArgs e)
        {
            int idMedico;
            if (!int.TryParse(ddlMedicoModificar.SelectedValue, out idMedico))
            {
                lblErrorSeleccionMedico.Text = "Seleccioná un médico para continuar.";
                lblErrorSeleccionMedico.Visible = true;
                pnlSeleccionarMedico.Visible = true;
                return;
            }

            Response.Redirect("AltaMedicos.aspx?id=" + idMedico);
        }

        protected void GvMedicos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "VerTurnos")
                return;

            int idMedico;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out idMedico))
                throw new InvalidOperationException("El profesional seleccionado no es válido.");

            List<Turno> turnos = turnoNegocio.listarDesdeFechaPorMedico(idMedico, DateTime.Today);
            GvTurnosMedico.DataSource = turnos;
            GvTurnosMedico.DataBind();
            lblTurnosMedico.Text = "Turnos futuros del profesional seleccionado.";
        }

        protected void GvMedicos_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = int.Parse(GvMedicos.DataKeys[e.RowIndex].Value.ToString());
            medicoNegocio.eliminar(id);
            cargarMedicos();
        }

        protected void GvMedicos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GvMedicos.PageIndex = e.NewPageIndex;
            cargarMedicos();
        }

    }
}