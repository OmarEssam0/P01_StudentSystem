using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace orm_task.models
{
    [PrimaryKey(nameof(StudentId) , nameof(CourseId))]
    public class StudentCourses
    {
        public int StudentId { get; set; }
        [ForeignKey(nameof(StudentId))]
        public Students student { get; set; }
        public int CourseId { get; set; }
        [ForeignKey(nameof(CourseId))]
        public Courses course { get; set; }


    }
}
