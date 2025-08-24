using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sales_Order_Application.Models
{
    public class StockItem
    {
        [Key]
        public int Id { get; set; }

        public int Quantity { get; set; }

        // Product
        public int ProductId { get; set; }
        public Product Product { get; set; }

        // Stock
        public int StockId { get; set; }
        public Stock Stock { get; set; }
    }
}
