using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taskkk
{
    internal class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [ForeignKey(nameof(Instructors))]
        public int InstructorId { get; set; }
        public Instructor Instructors { get; set; }
        
      
    }
}
