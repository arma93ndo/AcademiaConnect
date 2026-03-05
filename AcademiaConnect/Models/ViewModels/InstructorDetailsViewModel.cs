namespace AcademiaConnect.Models.ViewModels
{
    public class InstructorDetailsViewModel
    {   // Este modelo contendrá sólo lo que la vista de "Details" necesita.
        // Los datos del instructor que se está visualizando.
        public Instructor Instructor { get; set; }

        // La lista de Courses que el instructor imparte.
        public IEnumerable<Course>? CoursesList { get; set; }
    }
}
