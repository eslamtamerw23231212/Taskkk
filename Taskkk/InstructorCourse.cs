using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taskkk
{
    [PrimaryKey(nameof(InstId),nameof(CourseId))]
    internal class InstructorCourse
    {
        public int InstId { get; set; }
        [ForeignKey(nameof(InstId))]
        public Instructor Instructor { get; set; }
        public int CourseId { get; set; }
        [ForeignKey(nameof(CourseId))]
        public Course Course { get; set; }
    }
}
