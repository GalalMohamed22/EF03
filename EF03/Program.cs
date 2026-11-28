
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace EF03
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            
            OnlineLearningPlatformDBContext dBContext = new OnlineLearningPlatformDBContext();

            //if (!dBContext.Students.Any())
            //{
            //    dBContext.Students.Add
            //    (
            //        new Students
            //        {
            //            FullName = "Kareem Adel",
            //            Email = "kareem@example.com",
            //            DateOfBirth = new DateTime(1995, 5, 15)
            //        }
            //    );
            //    dBContext.Students.Add
            //        (
            //            new Students
            //            {
            //                FullName = "Sarah Ahmed",
            //                Email = "sarah@example.com",
            //                DateOfBirth = new DateTime(1996, 8, 20)
            //            }
            //        );
            //    dBContext.Students.Add
            //        (
            //            new Students
            //            {
            //                FullName = "Mohamed Ali",
            //                Email = "mohamed@example.com",
            //                DateOfBirth = new DateTime(1997, 12, 5)
            //            }
            //        );
            //    dBContext.Students.Add
            //        (
            //            new Students
            //            {
            //                FullName = "Laila Hassan",
            //                Email = "laila@example.com",
            //                DateOfBirth = new DateTime(1998, 3, 10)
            //            }
            //        );
            //    dBContext.Students.Add
            //        (
            //            new Students
            //            {
            //                FullName = "Omar Youssef",
            //                Email = "omar@example.com",
            //                DateOfBirth = new DateTime(1999, 7, 25)
            //            }
            //        );

            //   //await dBContext.SaveChangesAsync();


            //}



            //dBContext.Enrollments.AddRange(
            //       new Enrollments { StudentId = 1, CourseId = 1, Status = EnrollmentStatus.Active, ProgressPercentage = 30, FinalGrade = null },
            //       new Enrollments { StudentId = 1, CourseId = 2, Status = EnrollmentStatus.Completed, ProgressPercentage = 100, FinalGrade = 90 },
            //       new Enrollments { StudentId = 2, CourseId = 1, Status = EnrollmentStatus.Completed, ProgressPercentage = 100, FinalGrade = 85 },
            //       new Enrollments { StudentId = 2, CourseId = 3, Status = EnrollmentStatus.Active, ProgressPercentage = 55, FinalGrade = null },
            //       new Enrollments { StudentId = 3, CourseId = 2, Status = EnrollmentStatus.Dropped, ProgressPercentage = 10, FinalGrade = null },
            //       new Enrollments { StudentId = 3, CourseId = 4, Status = EnrollmentStatus.Active, ProgressPercentage = 70, FinalGrade = null },
            //       new Enrollments { StudentId = 4, CourseId = 3, Status = EnrollmentStatus.Completed, ProgressPercentage = 100, FinalGrade = 78 },
            //       new Enrollments { StudentId = 4, CourseId = 5, Status = EnrollmentStatus.Dropped, ProgressPercentage = 20, FinalGrade = null }
            //);
            //await dBContext.SaveChangesAsync();

            #region Create

            // q1
            //var instructor = new Instructors { FullName = "Ahmed Samir", Email = "ahmed@example.com" };
            //dBContext.Instructors.Add(instructor);
            //await dBContext.SaveChangesAsync();
            //Console.WriteLine($"Generated Id: {instructor.InstructorId}");



            // Q2
            //int instructorId = 1;
            //int categoryId = 2;

            //var instructor = dBContext.Instructors.Find(instructorId);
            //var category = dBContext.Categories.Find(categoryId);

            //if (instructor == null || category == null)
            //{
            //    Console.WriteLine("Instructor or category does not exist.");
            //}
            //else
            //{
            //    var course = new Courses
            //    {
            //        Title = "New Course",
            //        InstructorId = instructorId,
            //        CategoryId = categoryId,
            //        Description = "This is a new course.",
            //    };
            //    dBContext.Courses.Add(course);
            //    dBContext.SaveChanges();
            //    Console.WriteLine($"Course added with Id: {course.CourseId}");
            //}




            // Q3
            //var students = new List<Students>
            //{
            //    new Students { FullName = "Nour Hassan", Email = "nour@example.com", DateOfBirth = new DateTime(2000, 1, 10) },
            //    new Students { FullName = "Adam Khaled", Email = "adam@example.com", DateOfBirth = new DateTime(2001, 4, 22) },
            //    new Students { FullName = "Salma Tarek", Email = "salma@example.com", DateOfBirth = new DateTime(2002, 9, 3) }
            //};

            //dBContext.Students.AddRange(students);
            ////dBContext.SaveChanges();

            //foreach (var s in students)
            //    Console.WriteLine($"{s.FullName}: Id = {s.StudentId}");


            // Q4
            //int studentId = 1;
            //int courseId = 3;

            //var student = dBContext.Students.Find(studentId);
            //if (student == null)
            //{
            //    Console.WriteLine("Refused: student does not exist.");
            //    return;
            //}

            //var course = dBContext.Courses.Find(courseId);
            //if (course == null)
            //{
            //    Console.WriteLine("Refused: course does not exist.");
            //    return;
            //}

            //if (!course.IsPublished)
            //{
            //    Console.WriteLine("Refused: course is not published.");
            //    return;
            //}

            //bool alreadyEnrolled = dBContext.Enrollments
            //    .Any(e => e.StudentId == studentId && e.CourseId == courseId);
            //if (alreadyEnrolled)
            //{
            //    Console.WriteLine("Refused: student is already enrolled in this course.");
            //    return;
            //}

            //dBContext.Enrollments.Add(new Enrollments
            //{
            //    StudentId = studentId,
            //    CourseId = courseId,
            //    Status = EnrollmentStatus.Active,
            //    ProgressPercentage = 0
            //});
            //dBContext.SaveChanges();
            //Console.WriteLine("Enrollment added.");





            #endregion

            #region Read 

            //Q1
            //var Course01 = dBContext.Courses.Find(3);
            //var Course02 = dBContext.Courses.FirstOrDefault(c => c.Title == "New Course");

            //if (Course01 == null || Course02 == null)
            //{
            //    Console.WriteLine("Not Found");
            //}
            //Console.WriteLine(dBContext?.Entry(Course01).State);



            //Q2
            //var courses = dBContext.Courses.
            //    Where(c => c.Price <= 90 && c.Price >= 50)
            //    .OrderByDescending(c => c.Price);

            //foreach (var item in courses)
            //{
            //    Console.WriteLine($"Title: {item.Title}, Level: {item.Level}, Price: {item.Price}");
            //}



            ////Q3
            //var SubCategorys = dBContext.Categories
            //    .Where(c => c.ParentCategoryId != null).ToList();

            //Console.WriteLine("Sub-categories:");
            //foreach (var c in SubCategorys)
            //    Console.WriteLine(c.Name);


            //var topLevel = dBContext.Categories
            //    .Where(c => c.ParentCategoryId == null)
            //    .ToList();

            //Console.WriteLine("Top level categories:");
            //foreach (var c in topLevel)
            //    Console.WriteLine(c.Name);



            //Q4
            //var studentIds = dBContext.Enrollments
            //    .Where(e => e.CourseId == 1)
            //    .Select(e => e.StudentId)
            //    .ToList();

            //Console.WriteLine($"Enrolled students: {studentIds.Count}");

            //var students = dBContext.Students
            //    .Where(s => studentIds.Contains(s.StudentId))
            //    .ToList();

            //foreach (var s in students)
            //    Console.WriteLine(s.FullName);






            #endregion


            #region Update

            //Q1
            //var course = dBContext.Courses.Find(3);

            //if (course == null)
            //{
            //    Console.WriteLine("Course not found.");
            //}
            //else
            //{
            //    course.Price = 200;
            //    Console.WriteLine(dBContext.Entry(course).State);
            //    dBContext.SaveChanges();
            //    Console.WriteLine($"New price: {course.Price}");
            //}


            //Q2
            //int studentId = 1;
            //int courseId = 2;
            //var enrollment = dBContext.Enrollments.Find(studentId, courseId);
            //if (enrollment == null)
            //{
            //    Console.WriteLine("Enrollment not found.");
            //    return;
            //}

            //enrollment.ProgressPercentage = 100;
            //enrollment.Status = EnrollmentStatus.Completed;

            //dBContext.SaveChanges();
            //Console.WriteLine("Progress updated.");


            //Q3
            //var course = dBContext.Courses.Find(6);

            //if (course == null)
            //{
            //    Console.WriteLine("Course not found.");
            //}
            //else
            //{
            //    course.IsPublished = true;
            //    course.PublishedDate = DateTime.Now;
            //    dBContext.SaveChanges();
            //    Console.WriteLine("Course published.");
            //}






            #endregion


            #region Delete 

            //Q1
            //var enrollment = dBContext.Enrollments.Find(1, 2);

            //if (enrollment == null)
            //{
            //    Console.WriteLine("Enrollment not found.");
            //}
            //else
            //{
            //    dBContext.Enrollments.Remove(enrollment);
            //    dBContext.SaveChanges();
            //    Console.WriteLine("Student unenrolled.");
            //}




            ////Q2
            //// Version 1: unsafe
            //var category = dBContext.Categories.Find(1);
            //try
            //{
            //    dBContext.Categories.Remove(category);
            //    dBContext.SaveChanges();
            //}
            //catch (DbUpdateException ex)
            //{
            //    Console.WriteLine(ex.InnerException?.Message ?? ex.Message);
            //}

            //// Version 2: safe
            //var cat = dBContext.Categories.Find(1);
            //if (cat == null)
            //{
            //    Console.WriteLine("Category not found.");
            //}
            //else if (dBContext.Categories.Any(c => c.ParentCategoryId == cat.CategoryId))
            //{
            //    Console.WriteLine("Refused: category still has sub-categories.");
            //}
            //else
            //{
            //    dBContext.Categories.Remove(cat);
            //    dBContext.SaveChanges();
            //    Console.WriteLine("Category deleted.");
            //}


            // Q3
            //int courseId = 1;

            //var course = dBContext.Courses.Find(courseId);
            //if (course == null)
            //{
            //    Console.WriteLine("Course not found.");
            //    return;
            //}

            //int before = dBContext.Enrollments.Count(e => e.CourseId == courseId);
            //Console.WriteLine($"Enrollments before: {before}");

            //dBContext.Courses.Remove(course);
            //dBContext.SaveChanges();

            //int after = dBContext.Enrollments.Count(e => e.CourseId == courseId);
            //Console.WriteLine($"Enrollments after: {after}");

            // The enrollments were removed because the relationship between Course and
            // Enrollment is required (CourseId is a non-nullable FK), so EF Core uses
            // DeleteBehavior.Cascade by default. Deleting the course deletes its enrollments.






            #endregion


            #region Bulk Operations

            //// Bulk price raise
            //var level = CourseLevel.Beginner;

            //var updated = dBContext.Courses
            //    .Where(c => c.IsPublished && c.Level == level)
            //    .ExecuteUpdate(s => s.SetProperty(c => c.Price, c => c.Price * 1.10m));

            //Console.WriteLine($"Courses updated: {updated}");

            //// Bulk delete
            //int deleted = dBContext.Enrollments
            //    .Where(e => e.Status == EnrollmentStatus.Dropped)
            //    .ExecuteDelete();

            //Console.WriteLine($"Enrollments deleted: {deleted}");


            #endregion





        }
    }
}
