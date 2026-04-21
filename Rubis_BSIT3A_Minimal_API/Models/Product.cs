using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rubis_BSIT3A_Minimal_API.Models
{
    public class Product
    {
        public int ProductId { get; set; } // Primary key
        public string Name { get; set; } = string.Empty; // column Name
        public string? Description { get; set; } // column Description

        [Range(1, 1000000)]
        [Column(TypeName = "decimal(18,2)")] // FIX: Tells SQL Server exactly how to format the price
        public decimal Price { get; set; } // column Price
        [Range(0, 10000)]
        public int Stock { get; set; } // column Stock

        // Foreign Key and Navigation for Category
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        // Foreign Key and Navigation for Supplier
        public int SupplierId { get; set; }
        public Supplier? Supplier { get; set; }
    }
}
