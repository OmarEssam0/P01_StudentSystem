using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using System.Text;

namespace orm_task.models
{
    public class Students
    {
        public int StudentsId { get; set; }
        public string? Birthday { get; set; }
        [StringLength(100)]
        [Unicode(false)]
        public string? Name { get; set; }
        [MaxLength(10)]
        [Unicode(false)]
        public int? PhoneNumber { get; set; }
        [DataType(DataType.DateTime)]
        public string RegisteredOn { get; set; }

        public ICollection<StudentCourses> Courses { get; set; }

        public ICollection<HomeworkSubmissions> HomeworkSubmissions { get; set; }
    }
}
