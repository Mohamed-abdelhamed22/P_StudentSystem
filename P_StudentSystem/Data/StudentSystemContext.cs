using Microsoft.EntityFrameworkCore;
using P_StudentSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P_StudentSystem.Data
{
    public class StudentSystemContext : DbContext
    {
        public StudentSystemContext() { }

        public StudentSystemContext(DbContextOptions<StudentSystemContext> options)
            : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<Homework> Homeworks { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StudentCourse>()
                .HasKey(sc => new { sc.StudentId, sc.CourseId });

            modelBuilder.Entity<StudentCourse>()
                .HasOne(sc => sc.Student)
                .WithMany(s => s.StudentCourses)
                .HasForeignKey(sc => sc.StudentId);

            modelBuilder.Entity<StudentCourse>()
                .HasOne(sc => sc.Course)
                .WithMany(c => c.StudentCourses)
                .HasForeignKey(sc => sc.CourseId);

            // Seed some data
            modelBuilder.Entity<Student>().HasData(
                new Student { StudentId = 1, Name = "Ali Ahmed", RegisteredOn = DateTime.Now },
                new Student { StudentId = 2, Name = "Sara Mohamed", RegisteredOn = DateTime.Now }
            );

            modelBuilder.Entity<Course>().HasData(
                new Course { CourseId = 1, Name = "C# Basics", StartDate = DateTime.Now, EndDate = DateTime.Now.AddMonths(2), Price = 1000 },
                new Course { CourseId = 2, Name = "SQL Advanced", StartDate = DateTime.Now, EndDate = DateTime.Now.AddMonths(1), Price = 800 }
            );

            modelBuilder.Entity<StudentCourse>().HasData(
                new StudentCourse { StudentId = 1, CourseId = 1 },
                new StudentCourse { StudentId = 2, CourseId = 2 }
            );
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            optionsBuilder.UseSqlServer("Server=.;Database=StudentSystem;Trusted_Connection=True;TrustServerCertificate=True");
        }

    }
}
