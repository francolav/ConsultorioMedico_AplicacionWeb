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
        MedicoNegocio medicoNegocio = new MedicoNegocio();
        List<Medico> listaMedicos = new List<Medico>();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    listaMedicos = medicoNegocio.listar();
                    GvMedicos.DataSource = listaMedicos;
                    GvMedicos.DataBind();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void GvMedicos_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int id;
            if ((e.CommandName != "Editar" && e.CommandName != "Eliminar") ||
                !int.TryParse(Convert.ToString(e.CommandArgument), out id))
                return;

            if (e.CommandName == "Editar")
            {
                Response.Redirect("AltaMedicos.aspx?id=" + id, true);
                return;
            }

            medicoNegocio.eliminar(id);
            cargarMedicos();
        }

        private void cargarMedicos()
        {
            GvMedicos.DataSource = medicoNegocio.listar();
            GvMedicos.DataBind();
        }

        protected void btnAgregarMedico_Click(object sender, EventArgs e)
        {
            Response.Redirect("AltaMedicos.aspx");
        }
    }
}