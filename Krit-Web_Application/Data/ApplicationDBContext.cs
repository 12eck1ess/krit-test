using Krit_Web_Application.Models;
using Microsoft.EntityFrameworkCore;

namespace Krit_Web_Application.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options) { 
        }

        public DbSet<Krit> Krits { get; set; }
    }
}
