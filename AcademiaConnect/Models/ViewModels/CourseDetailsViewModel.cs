using System.ComponentModel.DataAnnotations;

namespace AcademiaConnect.Models.ViewModels
{
    public class CourseDetailsViewModel
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public int Credits { get; set; }
        public int InstructorId { get; set; }
        public string InstructorName { get; set; }
    }
}
