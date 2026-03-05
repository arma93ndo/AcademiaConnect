using System.ComponentModel.DataAnnotations;

namespace AcademiaConnect.Models
{
    public class Instructor
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Specialty { get; set; }

        // Propiedad de navegación: Un instructor tiene muchos cursos (Relación 1:N).
        public List<Course> Courses { get; set; } = new List<Course>();
    }
}
