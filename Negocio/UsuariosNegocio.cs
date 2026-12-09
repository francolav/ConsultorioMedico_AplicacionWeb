using Acceso_a_Datos;
using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class UsuariosNegocio
    {
        public const string PasswordTemporalInicial = "1234";

        public List<Usuario> listar()
        {
            List<Usuario> lista = new List<Usuario>();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("select IdUsuario, Username, PasswordHash, RequiereCambioClave, Activo, FechaCreacion, Eliminado from usuario where Eliminado = 0");
                datos.ejecutarConsulta();
                while (datos.Lector.Read())
                {
                    Usuario aux = new Usuario();
                    aux.IdUsuario = (int)datos.Lector["IdUsuario"];
                    aux.Username = (string)datos.Lector["Username"];
                    aux.PasswordHash = datos.Lector["PasswordHash"] != DBNull.Value ? (string)datos.Lector["PasswordHash"] : "";
                    aux.requiereCambioPassword = (bool)datos.Lector["RequiereCambioClave"];
                    aux.Activo = (bool)datos.Lector["Activo"];
                    aux.FechaCreacion = (DateTime)datos.Lector["FechaCreacion"];
                    aux.Eliminado = (bool)datos.Lector["Eliminado"];
                    lista.Add(aux);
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

        public Usuario buscarPorUsername(string username)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta(@"
                    select u.IdUsuario, u.Username, u.PasswordHash, u.IdRol,
                           u.RequiereCambioClave, u.Activo, u.FechaCreacion,
                           r.Nombre as NombreRol
                    from usuario u
                    inner join Rol r on r.IdRol = u.IdRol
                    where u.Username = @Username and u.Eliminado = 0");
                datos.setearParametro("@Username", username);
                datos.ejecutarConsulta();

                if (datos.Lector.Read())
                {
                    Usuario aux = new Usuario();
                    aux.IdUsuario = (int)datos.Lector["IdUsuario"];
                    aux.Username = (string)datos.Lector["Username"];
                    aux.PasswordHash = datos.Lector["PasswordHash"] != DBNull.Value ? (string)datos.Lector["PasswordHash"] : "";
                    aux.requiereCambioPassword = (bool)datos.Lector["RequiereCambioClave"];
                    aux.Activo = (bool)datos.Lector["Activo"];
                    aux.FechaCreacion = (DateTime)datos.Lector["FechaCreacion"];
                    aux.Rol = new Rol
                    {
                        Id = (int)datos.Lector["IdRol"],
                        Nombre = (string)datos.Lector["NombreRol"]
                    };
                    return aux;
                }

                return null;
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

        public Usuario autenticar(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
                return null;

            Usuario usuario = buscarPorUsername(username.Trim());
            if (usuario == null || !usuario.Activo || !verificarPassword(password, usuario.PasswordHash))
                return null;

            return usuario;
        }

        private bool verificarPassword(string password, string passwordHash)
        {
            if (string.IsNullOrEmpty(passwordHash))
                return false;

            byte[] hashGuardado;
            try
            {
                hashGuardado = Convert.FromBase64String(passwordHash);
            }
            catch (FormatException)
            {
                return false;
            }

            if (hashGuardado.Length != 48)
                return false;

            byte[] salt = new byte[16];
            byte[] hashEsperado = new byte[32];
            Buffer.BlockCopy(hashGuardado, 0, salt, 0, salt.Length);
            Buffer.BlockCopy(hashGuardado, salt.Length, hashEsperado, 0, hashEsperado.Length);

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256))
            {
                byte[] hashCalculado = pbkdf2.GetBytes(hashEsperado.Length);
                int diferencia = 0;
                for (int i = 0; i < hashEsperado.Length; i++)
                    diferencia |= hashEsperado[i] ^ hashCalculado[i];
                return diferencia == 0;
            }
        }

        public bool completarPrimerAcceso(string username, string claveTemporal, string nuevaPassword)
        {
            if (string.IsNullOrWhiteSpace(username) || !string.Equals(claveTemporal, PasswordTemporalInicial, StringComparison.Ordinal) || string.IsNullOrEmpty(nuevaPassword))
                return false;

            Usuario usuario = buscarPorUsername(username.Trim());
            if (usuario == null || !usuario.Activo || !usuario.requiereCambioPassword)
                return false;

            string nuevoHash = hashearPassword(nuevaPassword);
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("UPDATE Usuario SET PasswordHash = @NuevoHash, RequiereCambioClave = 0 WHERE IdUsuario = @IdUsuario AND PasswordHash = @PasswordTemporal AND Activo = 1 AND Eliminado = 0 AND RequiereCambioClave = 1; SELECT @@ROWCOUNT;");
                datos.setearParametro("@NuevoHash", nuevoHash);
                datos.setearParametro("@IdUsuario", usuario.IdUsuario);
                datos.setearParametro("@PasswordTemporal", usuario.PasswordHash);
                object filasActualizadas = datos.ejecutarScalar();
                return filasActualizadas != null && Convert.ToInt32(filasActualizadas) == 1;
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

        public void restablecerPassword(int idUsuario)
        {
            if (idUsuario <= 0)
                throw new ArgumentException("El usuario no es válido.", "idUsuario");

            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("UPDATE Usuario SET PasswordHash = @PasswordHash, RequiereCambioClave = 1 WHERE IdUsuario = @IdUsuario AND Activo = 1 AND Eliminado = 0; SELECT @@ROWCOUNT;");
                datos.setearParametro("@PasswordHash", hashearPassword(PasswordTemporalInicial));
                datos.setearParametro("@IdUsuario", idUsuario);
                object filasActualizadas = datos.ejecutarScalar();
                if (filasActualizadas == null || Convert.ToInt32(filasActualizadas) != 1)
                    throw new InvalidOperationException("No se pudo restablecer la contraseña de esa cuenta activa.");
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

        public void cambiarPasswordTemporal(int idUsuario, string nuevaPassword)
        {
            if (idUsuario <= 0)
                throw new ArgumentException("El usuario no es válido.", "idUsuario");
            if (string.IsNullOrWhiteSpace(nuevaPassword))
                throw new ArgumentException("La nueva contraseña es obligatoria.", "nuevaPassword");

            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("UPDATE Usuario SET PasswordHash = @PasswordHash, RequiereCambioClave = 0 WHERE IdUsuario = @IdUsuario AND Activo = 1 AND Eliminado = 0 AND RequiereCambioClave = 1; SELECT @@ROWCOUNT;");
                datos.setearParametro("@PasswordHash", hashearPassword(nuevaPassword));
                datos.setearParametro("@IdUsuario", idUsuario);
                object filasActualizadas = datos.ejecutarScalar();
                if (filasActualizadas == null || Convert.ToInt32(filasActualizadas) != 1)
                    throw new InvalidOperationException("No se pudo actualizar la contraseña temporal de la cuenta.");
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

        public void agregar(Usuario nuevoUsuario)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("insert into usuario (Username, PasswordHash, IdRol, RequiereCambioClave, Activo, FechaCreacion) values (@Username, @PasswordHash, @IdRol, @requiereCambioPassword, @Activo, @FechaCreacion)");
                string passwordHash = nuevoUsuario.requiereCambioPassword
                    ? hashearPassword(PasswordTemporalInicial)
                    : nuevoUsuario.PasswordHash;
                datos.setearParametro("@Username", nuevoUsuario.Username);
                datos.setearParametro("@PasswordHash", passwordHash);
                datos.setearParametro("@requiereCambioPassword", nuevoUsuario.requiereCambioPassword);
                datos.setearParametro("@Activo", nuevoUsuario.Activo);
                datos.setearParametro("@FechaCreacion", nuevoUsuario.FechaCreacion);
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

        public void modificar(Usuario usuario)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("update usuario set Username = @Username, PasswordHash = @PasswordHash, IdRol = @IdRol, RequiereCambioClave = @requiereCambioPassword, Activo = @Activo, FechaCreacion = @FechaCreacion where IdUsuario = @Id");
                string passwordHash = usuario.requiereCambioPassword
                    ? hashearPassword(PasswordTemporalInicial)
                    : usuario.PasswordHash;
                datos.setearParametro("@Username", usuario.Username);
                datos.setearParametro("@PasswordHash", passwordHash);
                datos.setearParametro("@requiereCambioPassword", usuario.requiereCambioPassword);
                datos.setearParametro("@Activo", usuario.Activo);
                datos.setearParametro("@FechaCreacion", usuario.FechaCreacion);
                datos.setearParametro("@Id", usuario.IdUsuario);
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

        public void eliminar(int idUsuario)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("update usuario set Eliminado = 1 where IdUsuario = @Id");
                datos.setearParametro("@Id", idUsuario);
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

        public bool usernameDisponible(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("SELECT COUNT(1) FROM Usuario WHERE Username = @Username");
                datos.setearParametro("@Username", username.Trim());
                object resultado = datos.ejecutarScalar();
                return resultado != null && Convert.ToInt32(resultado) == 0;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public int obtenerIdRolMedico()
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("SELECT TOP 1 IdRol FROM Rol WHERE LOWER(REPLACE(Nombre, N'é', N'e')) = N'medico'");
                object resultado = datos.ejecutarScalar();
                if (resultado == null || resultado == DBNull.Value)
                    throw new InvalidOperationException("No se encontró el rol de médico en la base de datos.");

                return Convert.ToInt32(resultado);
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public void altaUsuarioMedico(int idMedico, string username, int idRolMedico)
        {
            if (idMedico <= 0)
                throw new ArgumentException("Debe seleccionar un médico válido.");

            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("El nombre de usuario es obligatorio.");

            string hashTemporal = hashearPassword(PasswordTemporalInicial);
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta(@"
                    SET XACT_ABORT ON;
                    DECLARE @IdUsuario int;
                    BEGIN TRY
                        BEGIN TRANSACTION;

                        IF EXISTS (SELECT 1 FROM Usuario WITH (UPDLOCK, HOLDLOCK) WHERE Username = @Username)
                        BEGIN
                            ;THROW 50001, N'Ese nombre de usuario ya está en uso.', 1;
                        END;

                        IF NOT EXISTS (SELECT 1 FROM Medico WITH (UPDLOCK, HOLDLOCK) WHERE IdMedico = @IdMedico AND IdUsuario IS NULL AND Eliminado = 0)
                        BEGIN
                            ;THROW 50002, N'El médico ya tiene un usuario o no está disponible.', 1;
                        END;

                        INSERT INTO Usuario (Username, PasswordHash, IdRol, RequiereCambioClave, Activo, Eliminado)
                        VALUES (@Username, @PasswordHash, @IdRol, 1, 1, 0);
                        SET @IdUsuario = CONVERT(int, SCOPE_IDENTITY());

                        UPDATE Medico SET IdUsuario = @IdUsuario WHERE IdMedico = @IdMedico AND IdUsuario IS NULL AND Eliminado = 0;
                        IF @@ROWCOUNT <> 1
                        BEGIN
                            ;THROW 50003, N'No se encontró un médico disponible para asociar el usuario.', 1;
                        END;

                        COMMIT TRANSACTION;
                        SELECT @IdUsuario;
                    END TRY
                    BEGIN CATCH
                        IF @@TRANCOUNT > 0
                            ROLLBACK TRANSACTION;
                        THROW;
                    END CATCH;");
                datos.setearParametro("@Username", username.Trim());
                datos.setearParametro("@PasswordHash", hashTemporal);
                datos.setearParametro("@IdRol", idRolMedico);
                datos.setearParametro("@IdMedico", idMedico);
                datos.ejecutarConsulta();
                if (!datos.Lector.Read())
                    throw new InvalidOperationException("No se pudo crear la cuenta del médico.");
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        public bool altaUsuarioAdministrador(int idAdministradorActual, string passwordAdministradorActual, string username, string nombre, string apellido, string email, string telefono)
        {
            if (idAdministradorActual <= 0)
                throw new ArgumentException("El administrador actual no es válido.", "idAdministradorActual");
            if (string.IsNullOrWhiteSpace(passwordAdministradorActual))
                return false;
            if (string.IsNullOrWhiteSpace(username) || username.Trim().Length > 50)
                throw new ArgumentException("El nombre de usuario es obligatorio y no puede superar 50 caracteres.", "username");
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido))
                throw new ArgumentException("Nombre y apellido son obligatorios.");

            string passwordHashActual;
            AccesoDatos datosCredencial = new AccesoDatos();
            try
            {
                datosCredencial.setearConsulta(@"
                    SELECT u.PasswordHash
                    FROM Usuario u
                    INNER JOIN Rol r ON r.IdRol = u.IdRol
                    WHERE u.IdUsuario = @IdUsuario AND u.Activo = 1 AND u.Eliminado = 0
                      AND u.RequiereCambioClave = 0
                      AND LOWER(r.Nombre COLLATE Latin1_General_CI_AI) IN (N'administracion', N'administrador', N'admin')");
                datosCredencial.setearParametro("@IdUsuario", idAdministradorActual);
                datosCredencial.ejecutarConsulta();
                if (!datosCredencial.Lector.Read())
                    return false;
                passwordHashActual = Convert.ToString(datosCredencial.Lector["PasswordHash"]);
            }
            finally
            {
                datosCredencial.cerrarConexion();
            }

            if (!verificarPassword(passwordAdministradorActual, passwordHashActual))
                return false;

            string passwordHashTemporal = hashearPassword(PasswordTemporalInicial);
            AccesoDatos datosAlta = new AccesoDatos();
            try
            {
                datosAlta.setearConsulta(@"
                    SET XACT_ABORT ON;
                    DECLARE @IdRolAdministrador int;
                    DECLARE @IdUsuarioNuevo int;
                    BEGIN TRY
                        BEGIN TRANSACTION;

                        SELECT TOP 1 @IdRolAdministrador = IdRol
                        FROM Rol WITH (UPDLOCK, HOLDLOCK)
                        WHERE LOWER(Nombre COLLATE Latin1_General_CI_AI) IN (N'administracion', N'administrador', N'admin');

                        IF @IdRolAdministrador IS NULL
                            THROW 50010, N'No se encontró el rol de administrador en la base de datos.', 1;

                        IF NOT EXISTS (
                            SELECT 1
                            FROM Usuario u WITH (UPDLOCK, HOLDLOCK)
                            INNER JOIN Rol r ON r.IdRol = u.IdRol
                            WHERE u.IdUsuario = @IdAdministradorActual
                              AND u.PasswordHash = @PasswordHashActual
                              AND u.Activo = 1 AND u.Eliminado = 0 AND u.RequiereCambioClave = 0
                              AND LOWER(r.Nombre COLLATE Latin1_General_CI_AI) IN (N'administracion', N'administrador', N'admin'))
                        BEGIN
                            COMMIT TRANSACTION;
                            SELECT CAST(0 AS bit) AS Creado;
                            RETURN;
                        END;

                        IF EXISTS (SELECT 1 FROM Usuario WITH (UPDLOCK, HOLDLOCK) WHERE Username = @Username)
                            THROW 50011, N'Ese nombre de usuario ya está en uso.', 1;

                        INSERT INTO Usuario (Username, PasswordHash, IdRol, RequiereCambioClave, Activo, FechaCreacion, Eliminado)
                        VALUES (@Username, @PasswordHashTemporal, @IdRolAdministrador, 1, 1, GETDATE(), 0);
                        SET @IdUsuarioNuevo = CONVERT(int, SCOPE_IDENTITY());

                        INSERT INTO Recepcion (IdUsuario, Nombre, Apellido, Email, Telefono)
                        VALUES (@IdUsuarioNuevo, @Nombre, @Apellido, @Email, @Telefono);

                        COMMIT TRANSACTION;
                        SELECT CAST(1 AS bit) AS Creado;
                    END TRY
                    BEGIN CATCH
                        IF @@TRANCOUNT > 0
                            ROLLBACK TRANSACTION;
                        THROW;
                    END CATCH;");
                datosAlta.setearParametro("@IdAdministradorActual", idAdministradorActual);
                datosAlta.setearParametro("@PasswordHashActual", passwordHashActual);
                datosAlta.setearParametro("@Username", username.Trim());
                datosAlta.setearParametro("@PasswordHashTemporal", passwordHashTemporal);
                datosAlta.setearParametro("@Nombre", nombre.Trim());
                datosAlta.setearParametro("@Apellido", apellido.Trim());
                datosAlta.setearParametro("@Email", (object)(email ?? string.Empty));
                datosAlta.setearParametro("@Telefono", (object)(telefono ?? string.Empty));
                datosAlta.ejecutarConsulta();
                return datosAlta.Lector.Read() && Convert.ToBoolean(datosAlta.Lector["Creado"]);
            }
            finally
            {
                datosAlta.cerrarConexion();
            }
        }

        public PerfilUsuario obtenerPerfil(int idUsuario)
        {
            PerfilUsuario perfil = null;
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta(@"
                    SELECT u.Username, r.Nombre AS RolNombre, ISNULL(u.FotoPerfil, '') AS FotoPerfil,
                           CASE WHEN m.IdMedico IS NULL THEN ISNULL(rc.Nombre, '') ELSE ISNULL(m.Nombre, '') END AS Nombre,
                           CASE WHEN m.IdMedico IS NULL THEN ISNULL(rc.Apellido, '') ELSE ISNULL(m.Apellido, '') END AS Apellido,
                           CASE WHEN m.IdMedico IS NULL THEN ISNULL(rc.Email, '') ELSE ISNULL(m.Email, '') END AS Email,
                           CASE WHEN m.IdMedico IS NULL THEN ISNULL(rc.Telefono, '') ELSE ISNULL(m.Telefono, '') END AS Telefono,
                           CASE WHEN m.IdMedico IS NULL THEN 0 ELSE 1 END AS EsMedico
                    FROM Usuario u
                    INNER JOIN Rol r ON r.IdRol = u.IdRol
                    LEFT JOIN Recepcion rc ON rc.IdUsuario = u.IdUsuario
                    LEFT JOIN Medico m ON m.IdUsuario = u.IdUsuario AND m.Eliminado = 0
                    WHERE u.IdUsuario = @IdUsuario AND u.Activo = 1 AND u.Eliminado = 0");
                datos.setearParametro("@IdUsuario", idUsuario);
                datos.ejecutarConsulta();
                if (!datos.Lector.Read())
                    return null;

                bool esMedico = Convert.ToBoolean(datos.Lector["EsMedico"]);

                perfil = new PerfilUsuario
                {
                    IdUsuario = idUsuario,
                    Username = Convert.ToString(datos.Lector["Username"]),
                    RolNombre = Convert.ToString(datos.Lector["RolNombre"]),
                    Nombre = Convert.ToString(datos.Lector["Nombre"]),
                    Apellido = Convert.ToString(datos.Lector["Apellido"]),
                    Email = Convert.ToString(datos.Lector["Email"]),
                    Telefono = Convert.ToString(datos.Lector["Telefono"]),
                    Direccion = string.Empty,
                    FotoUrl = Convert.ToString(datos.Lector["FotoPerfil"]),
                    EsMedico = esMedico
                };
            }
            finally
            {
                datos.cerrarConexion();
            }

            if (perfil.EsMedico)
            {
                cargarEspecialidadesPerfil(perfil);
                cargarHorariosPerfil(perfil);
            }
            return perfil;
        }

        public void guardarPerfil(PerfilUsuario perfil)
        {
            if (perfil == null || perfil.IdUsuario <= 0)
                throw new ArgumentException("El perfil de usuario no es válido.", "perfil");

            if (perfil.EsMedico)
            {
                AccesoDatos datosMedico = new AccesoDatos();
                try
                {
                    datosMedico.setearConsulta(@"
                        UPDATE Medico
                        SET Nombre = @Nombre, Apellido = @Apellido, Telefono = @Telefono, Email = @Email, Direccion = @Direccion
                        WHERE IdUsuario = @IdUsuario AND Eliminado = 0;
                        UPDATE Usuario SET FotoPerfil = @FotoPerfil WHERE IdUsuario = @IdUsuario;");
                    datosMedico.setearParametro("@IdUsuario", perfil.IdUsuario);
                    datosMedico.setearParametro("@FotoPerfil", (object)(perfil.FotoUrl ?? string.Empty));
                    datosMedico.setearParametro("@Nombre", (object)(perfil.Nombre ?? string.Empty));
                    datosMedico.setearParametro("@Apellido", (object)(perfil.Apellido ?? string.Empty));
                    datosMedico.setearParametro("@Telefono", (object)(perfil.Telefono ?? string.Empty));
                    datosMedico.setearParametro("@Email", (object)(perfil.Email ?? string.Empty));
                    datosMedico.setearParametro("@Direccion", (object)(perfil.Direccion ?? string.Empty));
                    datosMedico.ejecutarAccion();
                }
                finally
                {
                    datosMedico.cerrarConexion();
                }
                return;
            }

            AccesoDatos datosRecepcion = new AccesoDatos();
            try
            {
                datosRecepcion.setearConsulta(@"
                    IF EXISTS (SELECT 1 FROM Recepcion WHERE IdUsuario = @IdUsuario)
                        UPDATE Recepcion
                        SET Nombre = @Nombre, Apellido = @Apellido, Email = @Email, Direccion = @Direccion,
                            Telefono = @Telefono
                        WHERE IdUsuario = @IdUsuario;
                    ELSE
                        INSERT INTO Recepcion (IdUsuario, Nombre, Apellido, Email, Direccion, Telefono)
                        VALUES (@IdUsuario, @Nombre, @Apellido, @Email, @Direccion, @Telefono);
                    UPDATE Usuario SET FotoPerfil = @FotoPerfil WHERE IdUsuario = @IdUsuario;");
                datosRecepcion.setearParametro("@IdUsuario", perfil.IdUsuario);
                datosRecepcion.setearParametro("@FotoPerfil", (object)(perfil.FotoUrl ?? string.Empty));
                datosRecepcion.setearParametro("@Nombre", (object)(perfil.Nombre ?? string.Empty));
                datosRecepcion.setearParametro("@Apellido", (object)(perfil.Apellido ?? string.Empty));
                datosRecepcion.setearParametro("@Email", (object)(perfil.Email ?? string.Empty));
                datosRecepcion.setearParametro("@Direccion", (object)(perfil.Direccion ?? string.Empty));
                datosRecepcion.setearParametro("@Telefono", (object)(perfil.Telefono ?? string.Empty));
                datosRecepcion.ejecutarAccion();
            }
            finally
            {
                datosRecepcion.cerrarConexion();
            }
        }

        private void cargarEspecialidadesPerfil(PerfilUsuario perfil)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta(@"SELECT DISTINCT e.Nombre
                    FROM Medico m
                    INNER JOIN Especialidades me ON me.IdMedico = m.IdMedico
                    INNER JOIN Especialidad e ON e.IdEspecialidad = me.IdEspecialidad
                    WHERE m.IdUsuario = @IdUsuario AND m.Eliminado = 0 AND e.Eliminado = 0
                    ORDER BY e.Nombre");
                datos.setearParametro("@IdUsuario", perfil.IdUsuario);
                datos.ejecutarConsulta();
                List<string> especialidades = new List<string>();
                while (datos.Lector.Read())
                    especialidades.Add(Convert.ToString(datos.Lector["Nombre"]));
                perfil.Especialidades = string.Join(", ", especialidades);
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        private void cargarHorariosPerfil(PerfilUsuario perfil)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta(@"
                    SELECT a.DiaAtencion, a.HoraInicio, a.HoraFin, e.Nombre AS Especialidad
                    FROM AgendaMedico a
                    INNER JOIN Medico m ON m.IdMedico = a.IdMedico
                    INNER JOIN Especialidad e ON e.IdEspecialidad = a.IdEspecialidad
                    WHERE m.IdUsuario = @IdUsuario AND m.Eliminado = 0 AND a.Eliminado = 0
                    ORDER BY a.DiaAtencion, a.HoraInicio");
                datos.setearParametro("@IdUsuario", perfil.IdUsuario);
                datos.ejecutarConsulta();
                while (datos.Lector.Read())
                {
                    int dia = Convert.ToInt32(datos.Lector["DiaAtencion"]);
                    perfil.Horarios.Add(new HorarioPerfil
                    {
                        Dia = nombreDiaPerfil(dia),
                        Especialidad = Convert.ToString(datos.Lector["Especialidad"]),
                        Horario = ((TimeSpan)datos.Lector["HoraInicio"]).ToString(@"hh\:mm") + " a " + ((TimeSpan)datos.Lector["HoraFin"]).ToString(@"hh\:mm")
                    });
                }
            }
            finally
            {
                datos.cerrarConexion();
            }
        }

        private string nombreDiaPerfil(int dia)
        {
            switch (dia)
            {
                case 1: return "Lunes";
                case 2: return "Martes";
                case 3: return "Miércoles";
                case 4: return "Jueves";
                case 5: return "Viernes";
                case 6: return "Sábado";
                case 7: return "Domingo";
                default: return "Día no definido";
            }
        }

        private string hashearPassword(string password)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(32);
                byte[] hashBytes = new byte[48];
                Buffer.BlockCopy(salt, 0, hashBytes, 0, 16);
                Buffer.BlockCopy(hash, 0, hashBytes, 16, 32);
                return Convert.ToBase64String(hashBytes);
            }
        }
    }
}