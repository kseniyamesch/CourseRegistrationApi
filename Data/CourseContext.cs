using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CourseRegistrationApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseRegistrationApi.Data
{
    public class CourseContext : DbContext
    {
        public CourseContext(DbContextOptions<CourseContext> options) : base(options) { }
        public DbSet<Student> Students { get; set; }
        public DbSet<Cursus> Cursussen { get; set; }
        public DbSet<Inschrijving> Inschrijvingen { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);



            modelBuilder.Entity<Inschrijving>()
            .HasOne(i => i.Student)
            .WithMany(s => s.Inschrijvingen)
            .HasForeignKey(i => i.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Inschrijving>()
            .HasOne(i => i.Cursus)
            .WithMany(c => c.Inschrijvingen)
            .HasForeignKey(i => i.CursusId)
            .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Inschrijving>()
            .HasIndex(i => new { i.StudentId, i.CursusId })
            .IsUnique();


            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, Naam = "Jansen", Voornaam = "Piet", Geboortedatum = new DateOnly(2000, 1, 1) },
                new Student { Id = 2, Naam = "De Vries", Voornaam = "Anna", Geboortedatum = new DateOnly(1999, 5, 23) }
            );
            modelBuilder.Entity<Cursus>().HasData(
                new Cursus { Id = 1, Naam = "Basis IT", MaxStudenten = 20, HuidigAantalIngeschreven = 2 },
                new Cursus { Id = 2, Naam = "DotNet", MaxStudenten = 15, HuidigAantalIngeschreven = 0 },
                new Cursus { Id = 3, Naam = "Java", MaxStudenten = 15, HuidigAantalIngeschreven = 0 },
                new Cursus { Id = 4, Naam = "FullStack", MaxStudenten = 15, HuidigAantalIngeschreven = 0 }
            );
            modelBuilder.Entity<Inschrijving>().HasData(
                new Inschrijving { Id = 1, StudentId = 1, CursusId = 1, IsWaitingList = false },
                new Inschrijving { Id = 2, StudentId = 2, CursusId = 1, IsWaitingList = false }
            );
        }
    }
}