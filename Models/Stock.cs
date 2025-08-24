using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales_Order_Application.Models
{
    public class Stock
    {
        [Key]
        public int Id { get; set; }
        public string Location { get; set; }

        public ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();

        public void AddProduct(Product product, int quantity)
        {
            var stockItem = StockItems.FirstOrDefault(si => si.ProductId == product.Id);
            if (stockItem != null)
            {
                stockItem.Quantity += quantity;
            }
            else
            {
                StockItems.Add(new StockItem
                {
                    ProductId = product.Id,
                    Product = product,
                    Quantity = quantity
                });
            }
        }

        public bool ReduceStock(int productId, int quantity)
        {
            var stockItem = StockItems.FirstOrDefault(si => si.ProductId == productId);
            if (stockItem != null && stockItem.Quantity >= quantity)
            {
                stockItem.Quantity -= quantity;
                return true;
            }
            return false;
        }

        public void DisplayStock()
        {
            foreach (var item in StockItems)
            {
                Console.WriteLine($"{item.Product.Name} - Quantity: {item.Quantity}, Price: {item.Product.Price}");
            }
        }
    }
}
