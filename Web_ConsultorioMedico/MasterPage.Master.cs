using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net.Mail;
using Dominio;
using Negocio;

namespace Web_ConsultorioMedico
{
    public partial class MasterPage : System.Web.UI.MasterPage
    {
        public void ConfigurarEncabezado(string titulo, string subtitulo, string textoSecundario = null, string textoPrimario = null)
        {
            litPageTitle.Text = titulo;
            litPaginaActual.Text = titulo;
            litPageSubtitle.Text = subtitulo;

            if (!string.IsNullOrEmpty(textoSecundario))
            {
                litBtnSecundario.Text = textoSecundario;
                btnSecundario.Visible = true;
            }
            else
            {
                btnSecundario.Visible = false;
            }

            if (!string.IsNullOrEmpty(textoPrimario))
            {
                btnPrimario.Text = textoPrimario;
                btnPrimario.Visible = true;
            }
            else
            {
                btnPrimario.Visible = false;
            }
        }

        public void ConfigurarAccionesEncabezado(string urlBotonPrimario, EventHandler accionBotonSecundario)
        {
            if (!string.IsNullOrEmpty(urlBotonPrimario))
                btnPrimario.NavigateUrl = ResolveUrl(urlBotonPrimario);

            if (accionBotonSecundario != null)
                btnSecundario.Click += accionBotonSecundario;
        }

        public void ConfigurarAccionBotonPrimario(string texto, EventHandler accion)
        {
            btnPrimario.Visible = false;
            btnPrimarioAccion.Text = texto;
            btnPrimarioAccion.Visible = true;
            btnPrimarioAccion.Click += accion;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Usuario usuario = SeguridadWeb.UsuarioActual(Context);
            if (!SeguridadWeb.AutorizarPagina(Context, Request.AppRelativeCurrentExecutionFilePath))
                Response.Redirect(usuario == null ? "~/Login.aspx" : usuario.requiereCambioPassword ? "~/CambiarPassword.aspx" : SeguridadWeb.PaginaInicio(usuario), true);

            string categoria = SeguridadWeb.CategoriaRol(usuario.Rol.Nombre);
            pnlAdministracionMenu.Visible = categoria == "Administracion";
            pnlMedicoMenu.Visible = categoria == "Medico";

            PerfilUsuario perfil = new UsuariosNegocio().obtenerPerfil(usuario.IdUsuario);
            if (perfil == null)
                throw new InvalidOperationException("No se pudo cargar el perfil del usuario autenticado.");
            ActualizarDatosSidebar(perfil);
        }

        private void ActualizarDatosSidebar(PerfilUsuario perfil)
        {
            string nombreCompleto = (perfil.Nombre + " " + perfil.Apellido).Trim();
            if (string.IsNullOrWhiteSpace(nombreCompleto))
                nombreCompleto = perfil.Username;

            lblNombreUsuario.Text = nombreCompleto;
            lblRolUsuario.Text = perfil.RolNombre;
            lblNombreCompletoMenu.Text = nombreCompleto;
            lblRolMenu.Text = perfil.RolNombre;

            string iniciales = obtenerIniciales(perfil.Nombre, perfil.Apellido, perfil.Username);
            litIniciales.Text = HttpUtility.HtmlEncode(iniciales);

            bool tieneFoto = esFotoPerfilValida(perfil.FotoUrl);
            litIniciales.Visible = !tieneFoto;
            imgAvatarSidebar.Visible = tieneFoto;
            if (tieneFoto)
                imgAvatarSidebar.ImageUrl = ResolveUrl(perfil.FotoUrl);
        }

        private string obtenerIniciales(string nombre, string apellido, string username)
        {
            string primerNombre = (nombre ?? string.Empty).Trim();
            string primerApellido = (apellido ?? string.Empty).Trim();
            if (primerNombre.Length > 0 && primerApellido.Length > 0)
                return (primerNombre.Substring(0, 1) + primerApellido.Substring(0, 1)).ToUpperInvariant();

            string fallback = string.IsNullOrWhiteSpace(primerNombre) ? (username ?? string.Empty).Trim() : primerNombre;
            return fallback.Length > 1 ? fallback.Substring(0, 2).ToUpperInvariant() : fallback.ToUpperInvariant();
        }

        private bool esFotoPerfilValida(string fotoUrl)
        {
            return !string.IsNullOrWhiteSpace(fotoUrl) && fotoUrl.StartsWith("~/UserPhotos/", StringComparison.OrdinalIgnoreCase);
        }

        private void CargarEditorPerfil(PerfilUsuario perfil)
        {
            txtPerfilNombre.Text = perfil.Nombre;
            txtPerfilApellido.Text = perfil.Apellido;
            txtPerfilEmail.Text = perfil.Email;
            txtPerfilTelefono.Text = perfil.Telefono;
            txtPerfilDireccion.Text = perfil.Direccion;
            litInicialesPerfil.Text = HttpUtility.HtmlEncode(obtenerIniciales(perfil.Nombre, perfil.Apellido, perfil.Username));

            bool tieneFoto = esFotoPerfilValida(perfil.FotoUrl);
            imgPerfilFoto.Visible = tieneFoto;
            litInicialesPerfil.Visible = !tieneFoto;
            if (tieneFoto)
                imgPerfilFoto.ImageUrl = ResolveUrl(perfil.FotoUrl);

            pnlDatosMedicoPerfil.Visible = perfil.EsMedico;
            pnlDatosAdministracionPerfil.Visible = !perfil.EsMedico;
            lblEspecialidadesPerfil.Text = string.IsNullOrWhiteSpace(perfil.Especialidades) ? "Sin especialidades asignadas" : perfil.Especialidades;
            rptHorariosPerfil.DataSource = perfil.Horarios;
            rptHorariosPerfil.DataBind();
            lblSinHorariosPerfil.Visible = perfil.EsMedico && perfil.Horarios.Count == 0;
            lblRolPerfil.Text = "Rol: " + perfil.RolNombre;
        }

        protected void btnAbrirPerfil_Click(object sender, EventArgs e)
        {
            pnlUserMenu.Visible = !pnlUserMenu.Visible;
            pnlEditorPerfil.Visible = false;
        }

        protected void btnEditarPerfil_Click(object sender, EventArgs e)
        {
            Usuario usuario = SeguridadWeb.UsuarioActual(Context);
            PerfilUsuario perfil = new UsuariosNegocio().obtenerPerfil(usuario.IdUsuario);
            if (perfil == null)
                throw new InvalidOperationException("No se encontró el perfil del usuario autenticado.");

            CargarEditorPerfil(perfil);
            lblPerfilMensaje.Text = string.Empty;
            pnlUserMenu.Visible = false;
            pnlEditorPerfil.Visible = true;
        }

        protected void btnCerrarPerfil_Click(object sender, EventArgs e)
        {
            pnlEditorPerfil.Visible = false;
        }

        protected void btnCancelarPerfil_Click(object sender, EventArgs e)
        {
            pnlEditorPerfil.Visible = false;
        }

        protected void btnGuardarPerfil_Click(object sender, EventArgs e)
        {
            pnlEditorPerfil.Visible = true;
            pnlUserMenu.Visible = false;

            string nombre = txtPerfilNombre.Text.Trim();
            string apellido = txtPerfilApellido.Text.Trim();
            string email = txtPerfilEmail.Text.Trim();
            string telefono = txtPerfilTelefono.Text.Trim();
            string direccion = txtPerfilDireccion.Text.Trim();

            if (fuFotoPerfil.HasFile && (fuFotoPerfil.PostedFile.ContentLength <= 0 || fuFotoPerfil.PostedFile.ContentLength > 4 * 1024 * 1024))
            {
                lblPerfilMensaje.Text = "La foto debe tener un tamaño máximo de 4 MB.";
                return;
            }

            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido))
            {
                lblPerfilMensaje.Text = "Nombre y apellido son obligatorios.";
                return;
            }
            if (nombre.Length > 50 || apellido.Length > 50 || email.Length > 254 || telefono.Length > 50 || direccion.Length > 300)
            {
                lblPerfilMensaje.Text = "Nombre y apellido admiten hasta 50 caracteres, correo 254, teléfono 50 y dirección 300.";
                return;
            }
            if (!string.IsNullOrWhiteSpace(email))
            {
                try
                {
                    new MailAddress(email);
                }
                catch (FormatException)
                {
                    lblPerfilMensaje.Text = "Ingresá un correo electrónico válido.";
                    return;
                }
            }

            Usuario usuario = SeguridadWeb.UsuarioActual(Context);
            string fotoUrl;
            if (!IntentarGuardarFotoPerfil(out fotoUrl, nombre, apellido, usuario.IdUsuario))
                return;

            UsuariosNegocio usuariosNegocio = new UsuariosNegocio();
            PerfilUsuario perfil = usuariosNegocio.obtenerPerfil(usuario.IdUsuario);
            if (perfil == null)
                throw new InvalidOperationException("No se encontró el perfil del usuario autenticado.");

            perfil.Nombre = nombre;
            perfil.Apellido = apellido;
            perfil.Email = email;
            perfil.Telefono = telefono;
            perfil.Direccion = direccion;
            if (!string.IsNullOrEmpty(fotoUrl))
                perfil.FotoUrl = fotoUrl;

            usuariosNegocio.guardarPerfil(perfil);
            PerfilUsuario perfilActualizado = usuariosNegocio.obtenerPerfil(usuario.IdUsuario);
            if (perfilActualizado == null)
                throw new InvalidOperationException("El perfil se guardó, pero no se pudo volver a cargar.");

            ActualizarDatosSidebar(perfilActualizado);
            CargarEditorPerfil(perfilActualizado);
            pnlEditorPerfil.Visible = true;
            lblPerfilMensaje.Text = "El perfil se guardó correctamente.";
        }

        private bool IntentarGuardarFotoPerfil(out string fotoUrl, string nombre, string apellido, int idUsuario)
        {
            fotoUrl = null;
            if (!fuFotoPerfil.HasFile)
                return true;

            string extension = Path.GetExtension(fuFotoPerfil.FileName);
            if (!string.Equals(extension, ".jpg", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(extension, ".jpeg", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(extension, ".png", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(extension, ".gif", StringComparison.OrdinalIgnoreCase))
            {
                lblPerfilMensaje.Text = "El archivo debe ser una imagen JPG, PNG o GIF.";
                return false;
            }

            try
            {
                using (System.Drawing.Image imagen = System.Drawing.Image.FromStream(fuFotoPerfil.PostedFile.InputStream, true, true))
                {
                    AplicarOrientacionExif(imagen);
                    if (imagen.Width > 6000 || imagen.Height > 6000)
                    {
                        lblPerfilMensaje.Text = "La resolución de la imagen es demasiado grande.";
                        return false;
                    }

                    string carpeta = Server.MapPath("~/UserPhotos");
                    Directory.CreateDirectory(carpeta);
                    string nombrePerfil = string.Concat((nombre + apellido).Where(char.IsLetterOrDigit));
                    string nombreArchivo = nombrePerfil + "Perfil-" + idUsuario + ".jpg";
                    string rutaArchivo = Path.Combine(carpeta, nombreArchivo);
                    using (Bitmap imagenNormalizada = new Bitmap(imagen))
                        imagenNormalizada.Save(rutaArchivo, ImageFormat.Jpeg);

                    fotoUrl = "~/UserPhotos/" + nombreArchivo;
                    return true;
                }
            }
            catch (ArgumentException)
            {
                lblPerfilMensaje.Text = "No se pudo leer la imagen. Elegí un archivo JPG, PNG o GIF válido.";
                return false;
            }
        }

        private static void AplicarOrientacionExif(System.Drawing.Image imagen)
        {
            const int propiedadOrientacion = 0x0112;
            if (!imagen.PropertyIdList.Contains(propiedadOrientacion))
                return;

            PropertyItem orientacionExif = imagen.GetPropertyItem(propiedadOrientacion);
            if (orientacionExif.Value == null || orientacionExif.Value.Length < 2)
                return;

            ushort orientacion = BitConverter.ToUInt16(orientacionExif.Value, 0);
            RotateFlipType rotacion;
            switch (orientacion)
            {
                case 2: rotacion = RotateFlipType.RotateNoneFlipX; break;
                case 3: rotacion = RotateFlipType.Rotate180FlipNone; break;
                case 4: rotacion = RotateFlipType.Rotate180FlipX; break;
                case 5: rotacion = RotateFlipType.Rotate90FlipX; break;
                case 6: rotacion = RotateFlipType.Rotate90FlipNone; break;
                case 7: rotacion = RotateFlipType.Rotate270FlipX; break;
                case 8: rotacion = RotateFlipType.Rotate270FlipNone; break;
                default: return;
            }

            imagen.RotateFlip(rotacion);
        }

        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Login.aspx", true);
        }
    }
}