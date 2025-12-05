using ManteioCrudOper.Models;
using Microsoft.EntityFrameworkCore;

namespace ManteioCrudOper.AddDbContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        protected AppDbContext()
        {
        }
        
        public DbSet<EmployeeModel> Employees { get; set; }
    }
}
