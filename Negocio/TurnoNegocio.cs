using Acceso_a_Datos;
using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class TurnoNegocio
    {
        List<Turno> turnos = new List<Turno>();
        AccesoDatos datos = new AccesoDatos();
        public List<Turno> listar(int idMedico, int idEspecialidad)
        {
            try
            {
                datos.setearConsulta("select IdTurno, IdPaciente, IdMedico, idEspecialidad,Fecha, Hora, Estado from Turno where IdMedico = @idMedico  and idEspecialidad = @idEspecialidad;");
                datos.setearParametro("@idmedico", idMedico);
                datos.setearParametro("@idEspecialidad", idEspecialidad);
                datos.ejecutarConsulta();
                while (datos.Lector.Read())
                {
                    Turno aux = new Turno();
                    aux.Id = (int)datos.Lector["IdTurno"];
                    aux.IdPaciente = (int)datos.Lector["IdPaciente"];
                    aux.IdMedico = (int)datos.Lector["IdMedico"];
                    aux.IdEspecialidad = (int)datos.Lector["idEspecialidad"];
                    aux.Fecha = (DateTime)datos.Lector["Fecha"];
                    aux.Hora = (TimeSpan)datos.Lector["Hora"];
                    aux.Estado = (int)datos.Lector["Estado"];
                    turnos.Add(aux);
                }
                return turnos;
            }
            catch (Exception Ex)
            {

                throw Ex;
            }
            finally
            { datos.cerrarConexion(); }
        }

        public List<Turno> listarPorMedico(int idMedico)
        {
            List<Turno> turnosMedico = new List<Turno>();
            AccesoDatos datosTurnos = new AccesoDatos();
            try
            {
                datosTurnos.setearConsulta(@"SELECT t.IdTurno, t.IdPaciente, t.IdMedico, t.IdEspecialidad, t.Fecha, t.Hora, t.Estado,
                    p.Nombre + ' ' + p.Apellido AS PacienteNombre, e.Nombre AS EspecialidadNombre
                    FROM Turno t
                    INNER JOIN Paciente p ON p.IdPaciente = t.IdPaciente
                    INNER JOIN Especialidad e ON e.IdEspecialidad = t.IdEspecialidad
                    WHERE t.IdMedico = @IdMedico
                    ORDER BY t.Fecha, t.Hora");
                datosTurnos.setearParametro("@IdMedico", idMedico);
                datosTurnos.ejecutarConsulta();
                while (datosTurnos.Lector.Read())
                {
                    Turno turno = new Turno();
                    turno.Id = (int)datosTurnos.Lector["IdTurno"];
                    turno.IdPaciente = (int)datosTurnos.Lector["IdPaciente"];
                    turno.IdMedico = (int)datosTurnos.Lector["IdMedico"];
                    turno.IdEspecialidad = (int)datosTurnos.Lector["IdEspecialidad"];
                    turno.Fecha = (DateTime)datosTurnos.Lector["Fecha"];
                    turno.Hora = (TimeSpan)datosTurnos.Lector["Hora"];
                    turno.Estado = (int)datosTurnos.Lector["Estado"];
                    turno.PacienteNombre = (string)datosTurnos.Lector["PacienteNombre"];
                    turno.EspecialidadNombre = (string)datosTurnos.Lector["EspecialidadNombre"];
                    turnosMedico.Add(turno);
                }
                return turnosMedico;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                datosTurnos.cerrarConexion();
            }
        }

        public List<Turno> listarDesdeFechaPorMedico(int idMedico, DateTime fecha)
        {
            List<Turno> turnosDelDia = new List<Turno>();
            AccesoDatos datosTurnos = new AccesoDatos();
            try
            {
                datosTurnos.setearConsulta(@"SELECT t.IdTurno, t.IdPaciente, t.IdMedico, t.IdEspecialidad, t.Fecha, t.Hora, t.Estado,
                    p.Nombre AS PacienteNombre, p.Apellido AS PacienteApellido, p.FechaNacimiento AS PacienteFechaNacimiento,
                    p.Telefono AS PacienteTelefono, p.Email AS PacienteEmail, e.Nombre AS EspecialidadNombre
                    FROM Turno t
                    INNER JOIN Paciente p ON p.IdPaciente = t.IdPaciente
                    INNER JOIN Especialidad e ON e.IdEspecialidad = t.IdEspecialidad
                    WHERE t.IdMedico = @IdMedico AND t.Fecha >= @Fecha
                    ORDER BY t.Fecha, t.Hora");
                datosTurnos.setearParametro("@IdMedico", idMedico);
                datosTurnos.setearParametro("@Fecha", fecha.Date);
                datosTurnos.ejecutarConsulta();
                while (datosTurnos.Lector.Read())
                {
                    Turno turno = new Turno();
                    turno.Id = (int)datosTurnos.Lector["IdTurno"];
                    turno.IdPaciente = (int)datosTurnos.Lector["IdPaciente"];
                    turno.IdMedico = (int)datosTurnos.Lector["IdMedico"];
                    turno.IdEspecialidad = (int)datosTurnos.Lector["IdEspecialidad"];
                    turno.Fecha = (DateTime)datosTurnos.Lector["Fecha"];
                    turno.Hora = (TimeSpan)datosTurnos.Lector["Hora"];
                    turno.Estado = (int)datosTurnos.Lector["Estado"];
                    turno.PacienteNombre = (string)datosTurnos.Lector["PacienteNombre"];
                    turno.PacienteApellido = (string)datosTurnos.Lector["PacienteApellido"];
                    turno.PacienteFechaNacimiento = (DateTime)datosTurnos.Lector["PacienteFechaNacimiento"];
                    turno.PacienteTelefono = datosTurnos.Lector["PacienteTelefono"] == DBNull.Value ? string.Empty : (string)datosTurnos.Lector["PacienteTelefono"];
                    turno.PacienteEmail = datosTurnos.Lector["PacienteEmail"] == DBNull.Value ? string.Empty : (string)datosTurnos.Lector["PacienteEmail"];
                    turno.EspecialidadNombre = (string)datosTurnos.Lector["EspecialidadNombre"];
                    turnosDelDia.Add(turno);
                }
                return turnosDelDia;
            }
            finally
            {
                datosTurnos.cerrarConexion();
            }
        }

        public List<Turno> buscarDesdeFechaPorPaciente(string criterio, string tipoBusqueda, DateTime desdeFecha)
        {
            string campoBusqueda;
            if (tipoBusqueda == "DNI")
                campoBusqueda = "p.Dni";
            else if (tipoBusqueda == "Apellido")
                campoBusqueda = "p.Apellido";
            else
                throw new ArgumentException("El tipo de búsqueda debe ser Apellido o DNI.", "tipoBusqueda");

            List<Turno> resultados = new List<Turno>();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta(@"SELECT t.IdTurno, t.IdPaciente, t.IdMedico, t.IdEspecialidad, t.Fecha, t.Hora, t.Estado,
                    p.Nombre + ' ' + p.Apellido AS PacienteNombre, e.Nombre AS EspecialidadNombre
                    FROM Turno t
                    INNER JOIN Paciente p ON p.IdPaciente = t.IdPaciente
                    INNER JOIN Especialidad e ON e.IdEspecialidad = t.IdEspecialidad
                    WHERE t.Fecha >= @DesdeFecha AND " + campoBusqueda + @" LIKE @Criterio
                    ORDER BY t.Fecha, t.Hora");
                datos.setearParametro("@DesdeFecha", desdeFecha.Date);
                datos.setearParametro("@Criterio", "%" + criterio.Trim() + "%");
                datos.ejecutarConsulta();
                while (datos.Lector.Read())
                {
                    Turno turno = new Turno();
                    turno.Id = (int)datos.Lector["IdTurno"];
                    turno.IdPaciente = (int)datos.Lector["IdPaciente"];
                    turno.IdMedico = (int)datos.Lector["IdMedico"];
                    turno.IdEspecialidad = (int)datos.Lector["IdEspecialidad"];
                    turno.Fecha = (DateTime)datos.Lector["Fecha"];
                    turno.Hora = (TimeSpan)datos.Lector["Hora"];
                    turno.Estado = (int)datos.Lector["Estado"];
                    turno.PacienteNombre = (string)datos.Lector["PacienteNombre"];
                    turno.EspecialidadNombre = (string)datos.Lector["EspecialidadNombre"];
                    resultados.Add(turno);
                }
                return resultados;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public bool cancelarTurno(int idTurno, DateTime fechaActual)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta(@"UPDATE Turno
                    SET Estado = @EstadoCancelado
                    WHERE IdTurno = @IdTurno AND Estado IN (@EstadoConfirmado, @EstadoReprogramado)
                        AND Fecha >= @FechaActual;
                    SELECT @@ROWCOUNT;");
                datos.setearParametro("@EstadoCancelado", Turno.EstadoCancelado);
                datos.setearParametro("@EstadoConfirmado", Turno.EstadoConfirmado);
                datos.setearParametro("@EstadoReprogramado", Turno.EstadoReprogramado);
                datos.setearParametro("@IdTurno", idTurno);
                datos.setearParametro("@FechaActual", fechaActual.Date);
                return Convert.ToInt32(datos.ejecutarScalar()) == 1;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public bool reprogramarTurno(int idTurno, DateTime nuevaFecha, TimeSpan nuevaHora, DateTime fechaActual)
        {
            if (nuevaFecha.Date < fechaActual.Date)
                return false;

            int idMedico;
            int idEspecialidad;
            AccesoDatos datosTurno = new AccesoDatos();
            try
            {
                datosTurno.setearConsulta(@"SELECT IdMedico, IdEspecialidad
                    FROM Turno
                    WHERE IdTurno = @IdTurno AND Estado IN (@EstadoConfirmado, @EstadoReprogramado)
                        AND Fecha >= @FechaActual");
                datosTurno.setearParametro("@IdTurno", idTurno);
                datosTurno.setearParametro("@EstadoConfirmado", Turno.EstadoConfirmado);
                datosTurno.setearParametro("@EstadoReprogramado", Turno.EstadoReprogramado);
                datosTurno.setearParametro("@FechaActual", fechaActual.Date);
                datosTurno.ejecutarConsulta();
                if (!datosTurno.Lector.Read())
                    return false;

                idMedico = (int)datosTurno.Lector["IdMedico"];
                idEspecialidad = (int)datosTurno.Lector["IdEspecialidad"];
            }
            finally
            {
                datosTurno.cerrarConexion();
            }

            AgendaMedicoNegocio agendaNegocio = new AgendaMedicoNegocio();
            List<AgendaMedico> agendas = agendaNegocio.cargarAgenda(idMedico, idEspecialidad);
            int diaAtencion = AgendaMedicoNegocio.ObtenerDiaAtencion(nuevaFecha);
            AgendaMedico agenda = agendas.Find(a => a.Dia == diaAtencion);
            if (agenda == null || agenda.DuracionTurno <= TimeSpan.Zero
                || nuevaHora < agenda.HoraInicio || nuevaHora >= agenda.HoraFin
                || (nuevaHora - agenda.HoraInicio).Ticks % agenda.DuracionTurno.Ticks != 0)
                return false;

            AccesoDatos datosActualizar = new AccesoDatos();
            try
            {
                datosActualizar.setearConsulta(@"UPDATE Turno
                    SET Fecha = @NuevaFecha, Hora = @NuevaHora, Estado = @EstadoReprogramado
                    WHERE IdTurno = @IdTurno AND Estado IN (@EstadoConfirmado, @EstadoReprogramado)
                        AND Fecha >= @FechaActual
                        AND NOT EXISTS (
                            SELECT 1 FROM Turno ocupado
                            WHERE ocupado.IdTurno <> Turno.IdTurno
                                AND ocupado.IdMedico = Turno.IdMedico
                                AND ocupado.IdEspecialidad = Turno.IdEspecialidad
                                AND ocupado.Fecha = @NuevaFecha AND ocupado.Hora = @NuevaHora
                                AND ocupado.Estado IN (@EstadoConfirmado, @EstadoReprogramado)
                        );
                    SELECT @@ROWCOUNT;");
                datosActualizar.setearParametro("@NuevaFecha", nuevaFecha.Date);
                datosActualizar.setearParametro("@NuevaHora", nuevaHora);
                datosActualizar.setearParametro("@EstadoReprogramado", Turno.EstadoReprogramado);
                datosActualizar.setearParametro("@EstadoConfirmado", Turno.EstadoConfirmado);
                datosActualizar.setearParametro("@IdTurno", idTurno);
                datosActualizar.setearParametro("@FechaActual", fechaActual.Date);
                return Convert.ToInt32(datosActualizar.ejecutarScalar()) == 1;
            }
            finally
            {
                datosActualizar.cerrarConexion();
            }
        }

        public bool registrarConsulta(int idTurno, int idMedico, DateTime fecha, string detalle)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta(@"INSERT INTO Historial (IdPaciente, IdMedico, Fecha, Diagnostico)
                    SELECT t.IdPaciente, t.IdMedico, t.Fecha, @Diagnostico
                    FROM Turno t
                    WHERE t.IdTurno = @IdTurno AND t.IdMedico = @IdMedico
                        AND t.Fecha = @Fecha AND t.Estado IN (@EstadoConfirmado, @EstadoReprogramado);
                    SELECT @@ROWCOUNT;");
                datos.setearParametro("@Diagnostico", detalle);
                datos.setearParametro("@EstadoConfirmado", Turno.EstadoConfirmado);
                datos.setearParametro("@EstadoReprogramado", Turno.EstadoReprogramado);
                datos.setearParametro("@IdTurno", idTurno);
                datos.setearParametro("@IdMedico", idMedico);
                datos.setearParametro("@Fecha", fecha.Date);
                return Convert.ToInt32(datos.ejecutarScalar()) == 1;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public List<Historial> listarHistorialPaciente(int idPaciente)
        {
            List<Historial> historial = new List<Historial>();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("SELECT Fecha, Diagnostico FROM Historial WHERE IdPaciente = @IdPaciente ORDER BY Fecha DESC, IdHistorial DESC");
                datos.setearParametro("@IdPaciente", idPaciente);
                datos.ejecutarConsulta();
                while (datos.Lector.Read())
                {
                    Historial consulta = new Historial();
                    consulta.Fecha = (DateTime)datos.Lector["Fecha"];
                    consulta.Diagnostico = datos.Lector["Diagnostico"] == DBNull.Value ? string.Empty : (string)datos.Lector["Diagnostico"];
                    historial.Add(consulta);
                }
                return historial;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public void agregar(Turno nuevo)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("INSERT INTO Turno (IdPaciente, IdMedico, IdEspecialidad, Fecha, Hora, Estado) VALUES (@idPaciente, @idMedico, @idEspecialidad, @fecha, @hora, @estado)");
                datos.setearParametro("@idPaciente", nuevo.IdPaciente);
                datos.setearParametro("@idMedico", nuevo.IdMedico);
                datos.setearParametro("@idEspecialidad", nuevo.IdEspecialidad);
                datos.setearParametro("@fecha", nuevo.Fecha.Date);
                datos.setearParametro("@hora", nuevo.Hora);
                datos.setearParametro("@estado", nuevo.Estado);
                datos.ejecutarAccion();
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
    }
}
