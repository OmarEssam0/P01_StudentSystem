using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace orm_task.models
{
    public class Courses
    {
        public int CoursesId { get; set; }
        [Unicode]
        public string? Description { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime StartDate { get; set; }
        [Unicode]
        [StringLength(80)]
        public string Name { get; set; }
        public decimal Price { get; set; }
            
        public ICollection<StudentCourses> students { get; set; }

        public ICollection<HomeworkSubmissions> homeworkSubmission {get; set;  }

        public ICollection<Resources> resources { get; set; }
    }
}
