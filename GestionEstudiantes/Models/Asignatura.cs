using System.ComponentModel.DataAnnotations;

namespace GestionEstudiantes.Models
{
    public class Asignatura
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = "";

        [Required]
        [StringLength(20)]
        public string Codigo { get; set; } = "";

        [Range(1, 10)]
        public int Creditos { get; set; }

        [Display(Name = "Docente")]
        public int DocenteId { get; set; }

        public Docente? Docente { get; set; }
    }
}
