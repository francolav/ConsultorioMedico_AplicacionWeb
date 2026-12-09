using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Turno
    {
        public int Id { get; set; }
        public int IdPaciente { get; set; }
        public int IdMedico { get; set; }
        public int IdEspecialidad { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }
        public const int EstadoConfirmado = 1;
        public const int EstadoReprogramado = 2;
        public const int EstadoCancelado = 3;

        public int Estado { get; set; }
        public string EstadoDescripcion
        {
            get
            {
                switch (Estado)
                {
                    case EstadoConfirmado: return "Confirmado";
                    case EstadoReprogramado: return "Reprogramado";
                    case EstadoCancelado: return "Cancelado";
                    default: return "Desconocido";
                }
            }
        }
        public string PacienteNombre { get; set; }
        public string PacienteApellido { get; set; }
        public DateTime PacienteFechaNacimiento { get; set; }
        public string PacienteTelefono { get; set; }
        public string PacienteEmail { get; set; }
        public string EspecialidadNombre { get; set; }

    }
}
