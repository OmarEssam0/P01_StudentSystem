using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace P02_SalesDatabase.P02_SalesDatabase.Models
{
    public class Store
    {
        public int StoreId { get; set; }
        [Unicode]
        [MaxLength(80)]
        public string Name { get; set; }
        public ICollection<Sale> sales { get; set; }

    }
}
