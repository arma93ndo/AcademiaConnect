using AcademiaConnect.Data;
using AcademiaConnect.Models;
using AcademiaConnect.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademiaConnect.Controllers
{
    public class InstructorsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InstructorsController(ApplicationDbContext context)
        {
                _context = context;
        }

        // GET: Instructors
        [HttpGet]
        public async Task<IActionResult> Index()
        {   // Este método consulta la tabla Instructors. Usa EF Core de forma asíncrona. Y regresa una lista de entidades.
            var instructors = await _context.Instructors.ToListAsync();
            return View(instructors);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        { 
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // Protección contra ataques XSS.
        public async Task<IActionResult> Create(Instructor instructor)
        {
            if (ModelState.IsValid)
            {   // Guardar en la BBDD.
                _context.Add(instructor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index)); // En caso de éxito, redirijo al usuario a la página Index de este controlador (Instructors).
            }

            return View(instructor); // Si hay fallas en las validaciones, lo devuelvo al mismo formulario.
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Creo un nuevo objeto del tipo de view model "InstructorDetailsViewModel".
            InstructorDetailsViewModel viewModel = new InstructorDetailsViewModel { 
                Instructor = await _context.Instructors.FindAsync(id)
            };
             
            if (viewModel.Instructor == null)
            {
                return NotFound();
            }

            // Consulto la BBDD para obtener la lista de los cursos impartidos por el instructor. 
            viewModel.CoursesList = _context.Courses.Where(i => i.InstructorId == id).ToList();

            return View(viewModel); // Si todo fue correcto, entonces regresamos el instructor a la vista.
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var instructor = await _context.Instructors.FindAsync(id);

            if (instructor == null)
            {
                return NotFound();
            }

            return View(instructor); // Si todo fue correcto, entonces regresamos el instructor a la vista.
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int? id, Instructor instructor)
        {
            if (id != instructor.Id )
            {   // Los datos no concuerdan.
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(instructor);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {   // Ocurrió un problema de concurrencia.
                    if (!InstructorExists(instructor.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            return View(instructor); // Regresa los datos a la vista origen.
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var instructor = await _context.Instructors.FirstOrDefaultAsync(e => e.Id == id);

            if (instructor == null)
            {
                return NotFound();
            }

            return View(instructor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var instructor = await _context.Instructors.FindAsync(id);

            if (instructor != null)
            {
                _context.Instructors.Remove(instructor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }


            return RedirectToAction(nameof(Index)); // Si falla las validaciones, lo devuelvo a la página de inicio de Instructors.
        }

        private bool InstructorExists(int id)
        {
            return _context.Instructors.Any(e => e.Id == id);
        }
    }
}
