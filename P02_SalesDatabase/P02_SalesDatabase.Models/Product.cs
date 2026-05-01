using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace P02_SalesDatabase.P02_SalesDatabase.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        [Unicode]
        [MaxLength(50)]
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public ICollection<Sale> sales { get; set; }


    }
}
