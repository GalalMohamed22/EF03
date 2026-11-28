using System.Collections.Generic;

namespace EF03
{
    internal class Students
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }

        public ICollection<Enrollments> Enrollments { get; set; } = new List<Enrollments>();
    }
}
