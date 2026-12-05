using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public Rol Rol { get; set; }
        public bool requiereCambioPassword { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public bool Eliminado { get; set; }
    }

    public class PerfilUsuario
    {
        public int IdUsuario { get; set; }
        public string Username { get; set; }
        public string RolNombre { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public string FotoUrl { get; set; }
        public bool EsMedico { get; set; }
        public string Especialidades { get; set; }
        public List<HorarioPerfil> Horarios { get; set; }

        public PerfilUsuario()
        {
            Horarios = new List<HorarioPerfil>();
        }
    }

    public class HorarioPerfil
    {
        public string Dia { get; set; }
        public string Especialidad { get; set; }
        public string Horario { get; set; }
    }
}
