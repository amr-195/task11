using Microsoft.EntityFrameworkCore;
using task11.Models;

namespace task11.DataAccess
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Specialization> Specializations { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=ClinicDB;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- Specializations ---
            modelBuilder.Entity<Specialization>().HasData(
                new Specialization { Id = 1, Name = "Cardiology" },
                new Specialization { Id = 2, Name = "Dermatology" },
                new Specialization { Id = 3, Name = "Neurology" }
            );
            modelBuilder.Entity<Doctor>().HasData(
               new Doctor { Id = 1, Name = "Dr. Ahmed Ali", Img = "doctor1.jpg", SpecializationId = 1 },
               new Doctor { Id = 2, Name = "Dr. Sara Hassan", Img = "doctor2.jpg", SpecializationId = 2 },
               new Doctor { Id = 3, Name = "Dr. Omar Youssef", Img = "doctor3.jpg", SpecializationId = 3 },
               new Doctor { Id = 4, Name = "Dr. Emily Davis", Img = "doctor4.jpg", SpecializationId = 1 }

           );

           
        }

    }
}