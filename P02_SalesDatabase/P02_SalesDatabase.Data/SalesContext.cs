using Microsoft.EntityFrameworkCore;
using P02_SalesDatabase.P02_SalesDatabase.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace P02_SalesDatabase.P02_SalesDatabase.Data
{
    internal class SalesContext : DbContext
    {
        public DbSet<Customer> customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Sale> Sale { get; set; }
        public DbSet<Store> Store { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.; Initial Catalog = EFTask2;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;"); optionsBuilder.UseSqlServer("Data Source=.; Initial Catalog = EFTask;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
        }
    }
}
