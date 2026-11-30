using GYMSystem_Part03.Entites;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GYMSystem_Part03.Context
{
    public class GymDBContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server =.; Database = GYMSystemDB; Trusted_Connection = True; TrustServerCertificate = True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        }

        #region DbSets

          public DbSet<Member> Members { get; set; } = default!;
          public DbSet<Plan> Plans { get; set; } = default!;
          public DbSet<Session> Sessions { get; set; } = default!;
          public DbSet<Trainer> Trainers { get; set; } = default!;

        #endregion
    }
}
