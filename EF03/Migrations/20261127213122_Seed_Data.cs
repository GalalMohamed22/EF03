using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EF03.Migrations
{
    /// <inheritdoc />
    public partial class Seed_Data : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "Description", "Name", "ParentCategoryId" },
                values: new object[,]
                {
                    { 1, "All programming related courses", "Programming", null },
                    { 4, "Courses related to data science", "Data Science", null }
                });

            migrationBuilder.InsertData(
                table: "Instructors",
                columns: new[] { "InstructorId", "Email", "FullName", "ShortBio" },
                values: new object[,]
                {
                    { 1, "John.Doe@example.com", "John Doe", "John is a software engineer with 10 years of experience." },
                    { 2, "galal.mohamed@example.com", "Galal Mohamed", "Galal is a data scientist with a passion for machine learning." },
                    { 3, "ahmed.fawzey@example.com", "Ahmed Fawzey", "Ahmed is a web developer with a focus on front-end technologies." }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "Description", "Name", "ParentCategoryId" },
                values: new object[,]
                {
                    { 2, "Courses related to web development", "Web Development", 1 },
                    { 3, "Courses related to mobile development", "Mobile Development", 1 },
                    { 5, "Courses related to machine learning", "Machine Learning", 4 }
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "CourseId", "CategoryId", "Description", "InstructorId", "IsPublished", "Level", "Price", "PublishedDate", "Title" },
                values: new object[,]
                {
                    { 1, 1, "Learn the basics of C# programming language.", 1, true, 0, 49.99m, new DateTime(2026, 11, 27, 23, 31, 22, 268, DateTimeKind.Local).AddTicks(8258), "Introduction to C#" },
                    { 2, 1, "Deep dive into advanced C# programming concepts.", 2, true, 2, 99.99m, new DateTime(2026, 11, 27, 23, 31, 22, 268, DateTimeKind.Local).AddTicks(8318), "Advanced C# Techniques" },
                    { 6, 4, "Learn how to write effective unit tests for .NET applications.", 2, true, 0, 59.99m, new DateTime(2026, 11, 27, 23, 31, 22, 268, DateTimeKind.Local).AddTicks(8328), "Unit Testing in .NET" },
                    { 3, 2, "Master Entity Framework Core for data access in .NET applications.", 1, true, 1, 79.99m, new DateTime(2026, 11, 27, 23, 31, 22, 268, DateTimeKind.Local).AddTicks(8321), "Entity Framework Core" },
                    { 4, 3, "Build RESTful APIs using ASP.NET Core.", 2, true, 1, 89.99m, new DateTime(2026, 11, 27, 23, 31, 22, 268, DateTimeKind.Local).AddTicks(8323), "ASP.NET Core Web API" },
                    { 5, 3, "Create interactive web applications using Blazor WebAssembly.", 1, true, 1, 69.99m, new DateTime(2026, 11, 27, 23, 31, 22, 268, DateTimeKind.Local).AddTicks(8325), "Blazor WebAssembly" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "CourseId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "CourseId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "CourseId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "CourseId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "CourseId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "CourseId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "InstructorId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "InstructorId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "InstructorId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1);
        }
    }
}
