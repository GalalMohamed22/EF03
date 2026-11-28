using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF03
{
    internal class Instructors
    {
        public int InstructorId { get; set; }
        public string FullName { get; set; } = null!;
        public string Email {  get; set; } = null!;
        public string ? ShortBio { get; set; }
        public DateTime JoinDate { get; set; }

        public ICollection<Courses> Courses { get; set; } = new List<Courses>();

    }
}
