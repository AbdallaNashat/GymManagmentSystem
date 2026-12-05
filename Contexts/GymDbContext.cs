using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GymManagmentSystem.Contexts
{
    public class GymDbContext : DbContext
    {

        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
       
        public DbSet<Entities.Member> Members { get; set; }
        public DbSet<Entities.Trainer> Trainers { get; set; }
        public DbSet<Entities.Session> Sessions { get; set; }
        public DbSet<Entities.Plan> Plans { get; set; }
        public DbSet<Entities.MemberShip> MemberShips { get; set; }

    }
}
