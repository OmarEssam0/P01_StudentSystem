using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace orm_task.models
{
    public enum ResourcesType
    {
        canBeVideo ,
        Presentation,
        Document,
        other
    }
    public class Resources
    {
        public int ResourcesId { get; set; }
        public int CoursesId { get; set; }
        [ForeignKey(nameof(CoursesId))]
        public Courses Courses { get; set; }
        [StringLength(50)]
        [Unicode]
        public string Name { get; set; }
        public ResourcesType ResourceType { get; set; }
        [Unicode(false)]
        public string Url { get; set; }
    }
}
