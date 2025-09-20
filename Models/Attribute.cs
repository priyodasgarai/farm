using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;


namespace Farm.Models
{
    [Table("Attributes")]
    public class Attribute
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string SKU { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public int Size { get; set; }
        public int StockQuantity { get; set; }
        public decimal? Price { get; set; }
        public bool IsDefault { get; set; } = false;
        [Comment("0=Deactivate,1=Active")]
        public int Status { get; set; } = 1;
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public Product? Product { get; set; }

    }
}