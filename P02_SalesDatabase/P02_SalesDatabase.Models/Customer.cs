using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace P02_SalesDatabase.P02_SalesDatabase.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        [Unicode(false)]
        [MaxLength(100)]
        public string Name { get; set; }
        [Unicode]
        [MaxLength(80)]
        public string Email { get; set; }
        public string CreaditCardNumber { get; set; }
        public ICollection<Sale> sales { get; set; }
    }
}
