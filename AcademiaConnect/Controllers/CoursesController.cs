using AcademiaConnect.Data;
using AcademiaConnect.Models.ViewModels;
using AcademiaConnect.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace AcademiaConnect.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CoursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Courses
        [HttpGet]
        public async Task<IActionResult> Index()
        {   // Este método consulta la tabla Courses. Usa EF Core de forma asíncrona. Y regresa una lista de entidades.
            var courses = await _context.Courses.Include(c => c.Instructor).ToListAsync();
            // Eager loading: Carga los cursos y también la entidad del Instructor relacionado.
            return View(courses);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            CourseCreateViewModel viewModel = new CourseCreateViewModel { 
                // Llenamos la lista de instructores desde la BBDD.
                InstructorsList = _context.Instructors.Select(e => new SelectListItem { 
                                                                    Text = e.Name,
                                                                    Value = e.Id.ToString()
                                                                })
            };

            // Obtenemos los instructores y los pasamos al ViewBag o a un ViewModel.
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CourseCreateViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                // Mapeamos los datos del ViewModel a la Entidad de la BBDD (el modelo).
                var newCourse = new Course
                {
                    Title = viewModel.Title,
                    Credits = viewModel.Credits,
                    InstructorId = viewModel.InstructorId
                };

                _context.Courses.Add(newCourse);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            // En caso de que hubiera algún error (mal formado) debemos rellenar la lista de instructores de nuevo, antes de volver a la vista Create.
            // (esta lista se perdió en el camino).
            viewModel.InstructorsList = _context.Instructors.Select(e => new SelectListItem{ 
                                                                        Text = e.Name,
                                                                        Value = e.Id.ToString()
            });

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Course course = await _context.Courses.FindAsync(id);

            if (course == null)
            { 
                return NotFound();
            }

            // Pueblo una nueva instancia de mi View Model para Edit.
            CourseEditViewModel viewModel = new CourseEditViewModel
            {
                Id = id.GetValueOrDefault(),
                CourseCreateVM = new CourseCreateViewModel { 
                    Title = course.Title,
                    Credits = course.Credits,
                    InstructorId = course.InstructorId,
                    InstructorsList = _context.Instructors.Select(e => new SelectListItem
                    {
                        Text = e.Name,
                        Value = e.Id.ToString()
                    })
                }
            };

            return View(viewModel);            
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CourseEditViewModel viewModel)
        {
            if (viewModel.Id != id)
            { // Los datos no concuerdan.
                return NotFound();
            }

            if (ModelState.IsValid)
            {   // Si todo está correcto, guardamos los cambios en la BBDD. 
                Course modifiedCourse = new Course
                {
                    Id = viewModel.Id,
                    Title = viewModel.CourseCreateVM.Title,
                    Credits = viewModel.CourseCreateVM.Credits,
                    InstructorId = viewModel.CourseCreateVM.InstructorId
                };

                try
                {
                    _context.Update(modifiedCourse);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CourseExists(viewModel.Id))
                    {
                        return NotFound();
                    }
                    else 
                    {
                        throw;
                    }
                }
            }

            // En caso de que hubiera algún error (mal formado) debemos rellenar la lista de instructores de nuevo, antes de volver a la vista Create.
            // (esta lista se perdió en el camino).

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Course course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
            {
                return NotFound();
            }

            // Inicializo el View Model para "Details".
            CourseDetailsViewModel viewModel = new CourseDetailsViewModel
            {
                Id = course.Id,
                Title = course.Title,
                Credits = course.Credits,
                InstructorId = course.InstructorId
            };

            Instructor instructor = await _context.Instructors.FindAsync(viewModel.InstructorId);

            if (instructor == null)
            { 
                return NotFound();
            }

            viewModel.InstructorName = instructor.Name;

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Course course = await _context.Courses.FindAsync(id);

            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index)); // Si falla las validaciones, lo devuelvo a la página de inicio de Cursos.

        }

        private bool CourseExists(int id)
        {
            return _context.Courses.Any(c => c.Id == id);
        }
    }
}
