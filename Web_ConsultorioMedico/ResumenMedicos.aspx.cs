using System;
using System.Collections.Generic;
using System.Linq;
using Dominio;
using Negocio;

namespace Web_ConsultorioMedico
{
    public partial class ResumenMedicos : System.Web.UI.Page
    {
        private readonly MedicoNegocio medicoNegocio = new MedicoNegocio();
        private readonly TurnoNegocio turnoNegocio = new TurnoNegocio();

        protected void Page_Load(object sender, EventArgs e)
        {
            Usuario usuario = SeguridadWeb.UsuarioActual(Context);
            string categoria = SeguridadWeb.CategoriaRol(usuario.Rol.Nombre);
            bool esMedico = categoria == "Medico";

            Master.ConfigurarEncabezado("Resumen", esMedico ? "Resumen de tus próximos turnos" : "Resumen de administración", null, esMedico ? "Ver agenda completa" : null);
            if (esMedico)
                Master.ConfigurarAccionesEncabezado("~/Agenda.aspx", null);

            pnlResumenMedico.Visible = esMedico;
            pnlResumenAdministracion.Visible = categoria == "Administracion";
            if (IsPostBack || !esMedico)
                return;

            int idMedico = medicoNegocio.obtenerIdPorUsuario(usuario.IdUsuario);
            if (idMedico == 0)
            {
                lblMensaje.Text = "La cuenta no está asociada a un médico activo.";
                lblMensaje.Visible = true;
                return;
            }

            List<Turno> turnos = turnoNegocio.listarPorMedico(idMedico);
            DateTime hoy = DateTime.Today;
            lblTurnosHoy.Text = turnos.Count(t => t.Fecha.Date == hoy && (t.Estado == Turno.EstadoConfirmado || t.Estado == Turno.EstadoReprogramado)).ToString();
            lblTurnosProximos.Text = turnos.Count(t => t.Fecha.Date > hoy && t.Fecha.Date <= hoy.AddDays(7) && (t.Estado == Turno.EstadoConfirmado || t.Estado == Turno.EstadoReprogramado)).ToString();
        }
    }
}
