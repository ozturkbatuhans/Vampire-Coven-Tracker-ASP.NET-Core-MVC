using Microsoft.EntityFrameworkCore;
using VampireCovenTracker.Models;
using System;

namespace VampireCovenTracker.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            Database.EnsureCreated();
        }

        public DbSet<Vampire> Vampires { get; set; }
        public DbSet<Coven> Covens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Vampire>()
                .HasOne(v => v.Coven)
                .WithMany(c => c.Vampires)
                .HasForeignKey(v => v.CovenId);

            
            modelBuilder.Entity<Coven>().HasData(
                new Coven { Id = 1, Name = "Night", City = "Ankara", Founded = new DateTime(1700, 1, 1) },
                new Coven { Id = 2, Name = "Moon", City = "Gent", Founded = new DateTime(1850, 5, 10) },
                new Coven { Id = 3, Name = "Shadow", City = "Amsterdam", Founded = new DateTime(1920, 11, 20) }
            );

           
            modelBuilder.Entity<Vampire>().HasData(
                new Vampire { Id = 1, FullName = "Metehan", BirthYear = 1450, DateTurned = new DateTime(1476, 10, 31), BloodTypePreference = BloodTypePreference.AB, CovenId = 1 },
                new Vampire { Id = 2, FullName = "Batuhan", BirthYear = 1390, DateTurned = new DateTime(1420, 3, 15), BloodTypePreference = BloodTypePreference.O, CovenId = 1 },
                new Vampire { Id = 3, FullName = "Dilan", BirthYear = 1760, DateTurned = new DateTime(1789, 7, 14), BloodTypePreference = BloodTypePreference.A, CovenId = 2 }
            );
        }
    }
}