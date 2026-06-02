using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace SistemaBecasWeb.Models
{
    public class SolicitudBeca
    {
        [Key]
        public int IdSolicitud { get; set; }

        [Display(Name = "Nombre Estudiante")]
        [Required(ErrorMessage = "El nombre del estudiante es obligatorio")]
        [StringLength(100)]
        public string NombreEstudiante { get; set; } = string.Empty;

        [Display(Name = "RUT")]
        [Required(ErrorMessage = "El RUT es obligatorio")]
        [StringLength(12)]
        public string Rut { get; set; } = string.Empty;

        [Display(Name = "Carrera")]
        [Required(ErrorMessage = "La carrera es obligatoria")]
        [StringLength(100)]
        public string Carrera { get; set; } = string.Empty;

        [Display(Name = "Promedio de Notas")]
        [Required(ErrorMessage = "El promedio es obligatorio")]
        [Range(typeof(decimal), "1", "7",
            ErrorMessage = "El promedio debe estar entre 1 y 7")]
        [Precision(4, 2)]
        public decimal PromedioNotas { get; set; }

        [Display(Name = "Ingreso Familiar")]
        [Required]
        [Range(0, int.MaxValue,
            ErrorMessage = "El ingreso familiar debe ser mayor o igual a 0")]
        public int IngresoFamiliar { get; set; }

        [Display(Name = "Integrantes de la Familia")]
        [Required]
        [Range(1, 20,
            ErrorMessage = "Debe existir al menos un integrante")]
        public int IntegrantesFamilia { get; set; }

        [Display(Name = "Situación Laboral")]
        [Required(ErrorMessage = "La situación laboral es obligatoria")]
        public string SituacionLaboral { get; set; } = string.Empty;

        public int Puntaje { get; set; }

        public string Resultado { get; set; } = string.Empty;

        public string EstadoSolicitud { get; set; } = "Pendiente";

        public DateTime FechaSolicitud { get; set; } = DateTime.Now;
    }
}