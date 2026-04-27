using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace orm_task.models
{
    public enum ContentType
    {
        Pdf,
        Zip
    }
    public class HomeworkSubmissions
    {
        [Key]
        public int HomeworkId { get; set; }
        [Unicode(false)]
        public string content { get; set; }

        public ContentType ContentType { get; set; }
        public int CourseId { get; set; }
        [ForeignKey(nameof(CourseId))]
        public Courses Courses { get; set; }

        public int StudentId { get; set; }
        [ForeignKey(nameof(StudentId))]
        
        public Students Students { get; set; }
        public DateTime SubmissionTime { get; set; }
    }
}
