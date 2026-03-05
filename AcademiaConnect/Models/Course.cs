using System.ComponentModel.DataAnnotations;

namespace AcademiaConnect.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public int Credits { get; set; }

        // Foreign Key (clave foránea).
        [Display(Name = "Instructor")]
        public int InstructorId { get; set; }
        // Propiedad de navegación: El curso pertenece a solo un instructor.
        public Instructor Instructor { get; set; }
    }
}
