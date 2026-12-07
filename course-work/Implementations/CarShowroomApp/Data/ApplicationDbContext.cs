using CarShowroomApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CarShowroomApp.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Showroom> Showrooms => Set<Showroom>();
        public DbSet<Car> Cars => Set<Car>();
        public DbSet<Sale> Sales => Set<Sale>();
    }
}