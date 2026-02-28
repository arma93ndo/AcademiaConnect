using Microsoft.EntityFrameworkCore;

namespace AcademiaConnect.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        { }

        // Aquí abajo irán los DBSets utilizados por la BBDD.
    }
}
