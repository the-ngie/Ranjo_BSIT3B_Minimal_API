using System.ComponentModel.DataAnnotations.Schema;

namespace Ranjo_BSIT3B_Minimal_API.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        // Foreign Keys
        public int CategoryId { get; set; }
        public int SupplierId { get; set; }

        // Navigation Properties
        public Category? Category { get; set; }
        public Supplier? Supplier { get; set; }
    }
}
