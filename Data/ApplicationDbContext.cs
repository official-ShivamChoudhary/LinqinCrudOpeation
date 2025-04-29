using LinqinCrudOpeation.Models;
using Microsoft.EntityFrameworkCore;

namespace LinqinCrudOpeation.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) 
        {
        
        } 

        public DbSet<Student> students { get; set; }
        public DbSet<Registration> registrations { get; set; }
    }
}
