using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taskkk
{
    internal class Instructor
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int bonus { get; set; }
        public string address { get; set; }
        public decimal Salary { get; set; }
        public int HourRate { get; set; }
        public ICollection<InstructorCourse> InstructorCourses = new HashSet<InstructorCourse>();
        
    }
}
