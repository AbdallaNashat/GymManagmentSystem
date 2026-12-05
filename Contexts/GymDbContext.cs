using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GymManagmentSystem.Contexts
{
    public class GymDbContext : DbContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=GymDb;Trusted_Connection=True; TrustServerCertificate = true;");
        }
        public DbSet<Entities.Member> Members { get; set; }
        public DbSet<Entities.Trainer> Trainers { get; set; }
        public DbSet<Entities.Session> Sessions { get; set; }
        public DbSet<Entities.Plan> Plans { get; set; }
        public DbSet<Entities.MemberShip> MemberShips { get; set; }

    }
}
