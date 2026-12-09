using System.ComponentModel.DataAnnotations;

namespace GestionEstudiantes.Models
{
    public class Estudiante
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = "";

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Correo { get; set; } = "";

        [Required]
        [StringLength(100)]
        public string Carrera { get; set; } = "";
    }
}

