using Microsoft.EntityFrameworkCore;
using OnlineLearningPlatform.Enums;
using OnlineLearningPlatform.Models;
using System;
using System.Collections.Generic;
using System.Text;


namespace OnlineLearningPlatform.OnlinePlatformDbContext
{
    internal class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=.;Database=OnlineLearningDb;Trusted_Connection=True;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            modelBuilder.Entity<Instructor>().HasData(
                 new Instructor { Id = 1, FullName = "Dr. Tarek El-Sayed", Email = "tarek@edu.com", Bio = "Software Architect", JoinedAt = new DateTime(2025, 1, 10) },
                 new Instructor { Id = 2, FullName = "Eng. Mona Adel", Email = "mona@edu.com", Bio = "Backend Specialist", JoinedAt = new DateTime(2025, 3, 15) }
            );

            modelBuilder.Entity<Categories>().HasData(
                new Categories { Id = 1, Name = "Programming", Description = "All software tracks", ParentCategoryId = null },
                new Categories { Id = 2, Name = "Backend", Description = "Server-side development", ParentCategoryId = 1 },
                new Categories { Id = 3, Name = "ASP.NET Core", Description = ".NET Web APIs & EF Core", ParentCategoryId = 2 }
            );

            modelBuilder.Entity<Courses>().HasData(
                new Courses { Id = 1, Title = "C# Fundamentals", Price = 500m, Level = CourseLevel.Beginner, IsPublished = true, PublishedAt = new DateTime(2025, 5, 1), InstructorId = 1, CategoryId = 1 },
                new Courses { Id = 2, Title = "EF Core In Depth", Price = 900m, Level = CourseLevel.Intermediate, IsPublished = true, PublishedAt = new DateTime(2025, 6, 1), InstructorId = 2, CategoryId = 3 },
                new Courses { Id = 3, Title = "Microservices Architecture", Price = 1500m, Level = CourseLevel.Advanced, IsPublished = false, PublishedAt = null, InstructorId = 1, CategoryId = 2 }
            );


        }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Categories> Categories { get; set; }
        public DbSet<Courses> Courses { get; set; }
        public DbSet<Students> Students { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
    }
}
