using Microsoft.EntityFrameworkCore;
using AcademiaConnect.Models;

namespace AcademiaConnect.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        { }

        // Aquí abajo irán los DBSets utilizados por la BBDD.
        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
    }
}
