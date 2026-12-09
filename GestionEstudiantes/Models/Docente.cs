using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.Xml;

namespace GestionEstudiantes.Models
{
    public class Docente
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
        public string Especialidad { get; set; } = "";

        public ICollection<Asignatura> Asignaturas { get; set; } = new List<Asignatura>();
    }
}