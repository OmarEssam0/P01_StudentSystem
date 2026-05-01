using Microsoft.EntityFrameworkCore;
using orm_task.models;
using System;
using System.Collections.Generic;
using System.Text;

namespace orm_task.Data_Access
{
    public class StudentSystemContext : DbContext
    {
        public DbSet<Courses> courese { get; set; }
        public DbSet<HomeworkSubmissions> HomeworkSubmissions { get; set; }
        public DbSet<Resources> Resources { get; set; }
        public DbSet<StudentCourses> StudentCourses { get; set; }
        public DbSet<StudentCourses> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.; Initial Catalog = EFTask;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
        }
    }
}