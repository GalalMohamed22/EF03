using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF03
{
    internal class Categories
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = null!;
        public string ? Description { get; set; }
        
        public int? ParentCategoryId { get; set; }
        public Categories ? ParentCategory { get; set; }
        public ICollection<Categories> SubCategories { get; set; } = new List<Categories>();

        public ICollection<Courses> Courses { get; set; } = new List<Courses>();


    }
}
