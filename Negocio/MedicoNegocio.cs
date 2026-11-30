using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Acceso_a_Datos;
using Dominio;

namespace Negocio
{
    public class MedicoNegocio
    {
        List<Medico> lista = new List<Medico>();
        AccesoDatos datos = new AccesoDatos();

        public List<Medico> listar()
        {
            try
            {
                datos.setearConsulta("select  IdMedico, Apellido, Nombre, Matricula, Dni, Telefono, TelefonoAlternativo,Email,eliminado, IdEspecialidad from VW_MedicosEspecialidades");
                datos.ejecutarConsulta();
                while (datos.Lector.Read())
                {


                    Medico aux = new Medico();
                    aux.id = (int)datos.Lector["IdMedico"];
                    int existe = lista.FindIndex(m => m.id == aux.id);
                    if (existe == -1)
                    {
                        aux.Nombre = (string)datos.Lector["Nombre"];
                        aux.Apellido = (string)datos.Lector["Apellido"];
                        aux.Dni = (string)datos.Lector["Dni"];
                        aux.Matricula = (string)datos.Lector["Matricula"];
                        aux.Telefono = (string)datos.Lector["Telefono"];
                        aux.TelefonoAlternativo = (datos.Lector["TelefonoAlternativo"] != DBNull.Value) ? (string)datos.Lector["TelefonoAlternativo"] : "";
                        aux.Email = (datos.Lector["Email"] != DBNull.Value) ? (string)datos.Lector["Email"] : "";
                        aux.IdEspecialidades = new List<int>();
                        aux.IdEspecialidades.Add((int)datos.Lector["IdEspecialidad"]);
                        aux.Eliminado = (bool)datos.Lector["Eliminado"];
                        lista.Add(aux);
                    }
                    else
                    {
                        lista[existe].IdEspecialidades.Add((int)datos.Lector["IdEspecialidad"]);
                    }


                }
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public int obtenerIdPorUsuario(int idUsuario)
        {
            AccesoDatos consulta = new AccesoDatos();
            try
            {
                consulta.setearConsulta("select IdMedico from Medico where IdUsuario = @IdUsuario and Eliminado = 0");
                consulta.setearParametro("@IdUsuario", idUsuario);
                consulta.ejecutarConsulta();
                return consulta.Lector.Read() ? (int)consulta.Lector["IdMedico"] : 0;
            }
            finally
            {
                consulta.cerrarConexion();
            }
        }

        public void agregar(Medico nuevo)
        {
            AccesoDatos datosAlta = new AccesoDatos();
            try
            {
                StringBuilder consulta = new StringBuilder("BEGIN TRY BEGIN TRANSACTION; INSERT INTO Medico (Nombre, Apellido, Matricula, Dni, Telefono, TelefonoAlternativo, Email) VALUES (@Nombre, @Apellido, @Matricula, @Dni, @Telefono, @TelefonoAlternativo, @Email); DECLARE @IdMedico INT = CAST(SCOPE_IDENTITY() AS INT);");
                datosAlta.setearParametro("@Nombre", nuevo.Nombre);
                datosAlta.setearParametro("@Apellido", nuevo.Apellido);
                datosAlta.setearParametro("@Matricula", nuevo.Matricula);
                datosAlta.setearParametro("@Dni", nuevo.Dni);
                datosAlta.setearParametro("@Telefono", nuevo.Telefono);
                datosAlta.setearParametro("@TelefonoAlternativo", nuevo.TelefonoAlternativo);
                datosAlta.setearParametro("@Email", nuevo.Email);
                agregarEspecialidades(consulta, datosAlta, nuevo.IdEspecialidades, "@IdMedico");
                consulta.Append(" COMMIT TRANSACTION; END TRY BEGIN CATCH IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION; THROW; END CATCH;");
                datosAlta.setearConsulta(consulta.ToString());
                datosAlta.ejecutarAccion();
            }
            finally
            {
                datosAlta.cerrarConexion();
            }
        }

        public void modificar(Medico medico)
        {
            AccesoDatos datosEdicion = new AccesoDatos();
            try
            {
                StringBuilder consulta = new StringBuilder("BEGIN TRY BEGIN TRANSACTION; UPDATE Medico SET Nombre = @Nombre, Apellido = @Apellido, Matricula = @Matricula, Dni = @Dni, Telefono = @Telefono, TelefonoAlternativo = @TelefonoAlternativo, Email = @Email WHERE IdMedico = @Id; DELETE FROM Especialidades WHERE IdMedico = @Id;");
                datosEdicion.setearParametro("@Nombre", medico.Nombre);
                datosEdicion.setearParametro("@Apellido", medico.Apellido);
                datosEdicion.setearParametro("@Matricula", medico.Matricula);
                datosEdicion.setearParametro("@Dni", medico.Dni);
                datosEdicion.setearParametro("@Telefono", medico.Telefono);
                datosEdicion.setearParametro("@TelefonoAlternativo", medico.TelefonoAlternativo);
                datosEdicion.setearParametro("@Email", medico.Email);
                datosEdicion.setearParametro("@Id", medico.id);
                agregarEspecialidades(consulta, datosEdicion, medico.IdEspecialidades, "@Id");
                consulta.Append(" COMMIT TRANSACTION; END TRY BEGIN CATCH IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION; THROW; END CATCH;");
                datosEdicion.setearConsulta(consulta.ToString());
                datosEdicion.ejecutarAccion();
            }
            finally
            {
                datosEdicion.cerrarConexion();
            }
        }

        private void agregarEspecialidades(StringBuilder consulta, AccesoDatos accesoDatos, List<int> idsEspecialidad, string idMedico)
        {
            if (idsEspecialidad == null || idsEspecialidad.Count == 0) return;

            consulta.Append(" INSERT INTO Especialidades (IdMedico, IdEspecialidad) VALUES ");
            for (int i = 0; i < idsEspecialidad.Count; i++)
            {
                if (i > 0) consulta.Append(", ");
                string parametro = "@IdEspecialidad" + i;
                consulta.Append("(").Append(idMedico).Append(", ").Append(parametro).Append(")");
                accesoDatos.setearParametro(parametro, idsEspecialidad[i]);
            }
            consulta.Append(";");
        }

        public void eliminar(int id)
        {
            try
            {
                datos.setearConsulta("update Medico set Eliminado = 1 where IdMedico = @Id");
                datos.setearParametro("@Id", id);
                datos.ejecutarAccion();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
    }
}
