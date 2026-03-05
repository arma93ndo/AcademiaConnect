using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace AcademiaConnect.Models.ViewModels
{
    public class CourseCreateViewModel
    {   // Este modelo contendrá sólo lo que la vista de "Create" necesita.
        // Los datos del curso que vamos a crear.
        [Required]
        public string Title { get; set; }
        [Required]
        public int Credits { get; set; }

        // Id del instructor seleccionado (el resultado del Drop-down).
        public int InstructorId { get; set; }

        // La lista de instructores para poblar el Drop-down (usados en la vista).
        public IEnumerable<SelectListItem>? InstructorsList { get; set; }
    }
}
