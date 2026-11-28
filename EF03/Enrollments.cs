using System;

namespace EF03
{
    internal enum EnrollmentStatus
    {
        Active,
        Completed,
        Dropped
    }

    internal class Enrollments
    {
        public int StudentId { get; set; }
        public Students Student { get; set; } = null!;

        public int CourseId { get; set; }
        public Courses Course { get; set; } = null!;

        public DateTime EnrollmentDate { get; set; }
        public decimal ProgressPercentage { get; set; }
        public EnrollmentStatus Status { get; set; }
        public decimal? FinalGrade { get; set; }
    }
}
