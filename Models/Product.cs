using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Sales_Order_Application.Models
{
    [Index(nameof(Sku), IsUnique = true)]
    [Index(nameof(Name))]
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(120)]
        public string Name { get; set; }

        // code
        [MaxLength(64)]
        public string Sku { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 999999999999.99)]
        public decimal Price { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();

        [NotMapped]
        public int TotalInStock => StockItems?.Sum(si => si.Quantity) ?? 0;

        public override string ToString()
        {
            return $"Product [Id={Id}, Name={Name}, Price={Price}, Sku={Sku}, Active={IsActive}]";
        }
    }
}
