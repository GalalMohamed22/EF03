using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF03.Configurations
{
    internal class CourseConfiguration : IEntityTypeConfiguration<Courses>
    {
        public void Configure(EntityTypeBuilder<Courses> builder)
        {
            builder.HasKey(c => c.CourseId);
            builder.Property(c => c.Title)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Description)
                .IsRequired();

            builder.Property(c => c.Price)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(course => course.Level)
                .IsRequired();

            builder.Property(course => course.IsPublished)
                .IsRequired();

            builder.Property(course => course.PublishedDate);

            builder.HasOne(c => c.Instructor)
                .WithMany(i => i.Courses)
                .HasForeignKey(c => c.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasMany(c => c.Enrollments)
                .WithOne(e => e.Course)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);


            builder.HasData(
                new Courses
                {
                    CourseId = 1,
                    Title = "Introduction to C#",
                    Description = "Learn the basics of C# programming language.",
                    Price = 49.99m,
                    Level = CourseLevel.Beginner,
                    IsPublished = true,
                    PublishedDate = DateTime.Now,
                    InstructorId = 1,
                    CategoryId = 1
                },
                new Courses
                {
                    CourseId = 2,
                    Title = "Advanced C# Techniques",
                    Description = "Deep dive into advanced C# programming concepts.",
                    Price = 99.99m,
                    Level = CourseLevel.Advanced,
                    IsPublished = true,
                    PublishedDate = DateTime.Now,
                    InstructorId = 2,
                    CategoryId = 1
                },
                new Courses
                {
                    CourseId = 3,
                    Title = "Entity Framework Core",
                    Description = "Master Entity Framework Core for data access in .NET applications.",
                    Price = 79.99m,
                    Level = CourseLevel.Intermediate,
                    IsPublished = true,
                    PublishedDate = DateTime.Now,
                    InstructorId = 1,
                    CategoryId = 2
                },
                new Courses
                {
                    CourseId = 4,
                    Title = "ASP.NET Core Web API",
                    Description = "Build RESTful APIs using ASP.NET Core.",
                    Price = 89.99m,
                    Level = CourseLevel.Intermediate,
                    IsPublished = true,
                    PublishedDate = DateTime.Now,
                    InstructorId = 2,
                    CategoryId = 3
                },
                new Courses
                {
                    CourseId = 5,
                    Title = "Blazor WebAssembly",
                    Description = "Create interactive web applications using Blazor WebAssembly.",
                    Price = 69.99m,
                    Level = CourseLevel.Intermediate,
                    IsPublished = true,
                    PublishedDate = DateTime.Now,
                    InstructorId = 1,
                    CategoryId = 3
                },
                new Courses
                {
                    CourseId = 6,
                    Title = "Unit Testing in .NET",
                    Description = "Learn how to write effective unit tests for .NET applications.",
                    Price = 59.99m,
                    Level = CourseLevel.Beginner,
                    IsPublished = true,
                    PublishedDate = DateTime.Now,
                    InstructorId = 2,
                    CategoryId = 4
                }
            );




        }
    }
}
