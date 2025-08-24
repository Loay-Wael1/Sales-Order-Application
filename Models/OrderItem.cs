using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace Sales_Order_Application.Models
{
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }

        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }

        [Required]
        public int OrderId { get; set; }

        [ForeignKey(nameof(OrderId))]
        public Order Order { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SalePrice { get; set; }

        [Required]
        public int Quantity { get; set; }

        [NotMapped]
        public decimal TotalPrice => Quantity * SalePrice;

        public OrderItem() { } // EF Core needs this

        public OrderItem(Product product, int quantity, decimal salePrice)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than 0");

            if (product == null)
                throw new ArgumentNullException(nameof(product));

            if (quantity > product.TotalInStock)
                throw new ArgumentException("Not enough stock available");

            Product = product;
            ProductId = product.Id;
            SalePrice = salePrice;
            Quantity = quantity;
        }

        // Operator overloads
        public static OrderItem operator ++(OrderItem item)
        {
            if (item.Product != null && item.Quantity + 1 <= item.Product.TotalInStock)
                item.Quantity++;
            return item;
        }

        public static OrderItem operator --(OrderItem item)
        {
            if (item.Quantity > 0)
                item.Quantity--;
            return item;
        }

        public static OrderItem operator +(OrderItem item, int qnt)
        {
            if (item.Product != null && item.Quantity + qnt <= item.Product.TotalInStock)
                item.Quantity += qnt;
            return item;
        }

        public static OrderItem operator -(OrderItem item, int qnt)
        {
            if (item.Quantity - qnt >= 0)
                item.Quantity -= qnt;
            return item;
        }

        
        public void Print()
        {
            Console.WriteLine(
                $"OrderItem => Product: {Product?.Name}, SalePrice: {SalePrice}, Quantity: {Quantity}, Total: {TotalPrice}"
            );
        }

        public override string ToString()
        {
            return $"OrderItem [Product={Product?.Name}, SalePrice={SalePrice}, Quantity={Quantity}, Total={TotalPrice}]";
        }
    }

    
}
