using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace Sales_Order_Application.Models
{
    public enum OrderStatus
    {
        New,
        Hold,
        Paid,
        Canceled
    }

    public class Order
    {
        [Key]
        public int Id { get; set; }

        public int OrderNumber { get; private set; } = new Random().Next(1, 100000);

        public DateTime OrderDate { get; private set; } = DateTime.Now;

        public decimal TotalAmount { get; private set; }

        public OrderStatus Status { get; private set; } = OrderStatus.New;

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public ICollection<OrderItem> Items { get; private set; } = new List<OrderItem>();
        public ICollection<Transaction> Transactions { get; private set; } = new List<Transaction>();

        public Order() { }

        public Order(Customer customer, List<OrderItem> items)
        {
            if (customer == null) throw new ArgumentNullException(nameof(customer));
            if (items == null || items.Count == 0) throw new ArgumentException("Order must contain at least one item.");

            CreateOrder(customer, items);
        }

        public void CreateOrder(Customer customer, List<OrderItem> items)
        {
            if (customer == null) throw new ArgumentNullException(nameof(customer));
            if (items == null || items.Count == 0) throw new ArgumentException("Order must contain at least one item.");

            Customer = customer;
            CustomerId = customer.Id;
            Items = items;
            CalculateTotal();
            Status = OrderStatus.New;
        }

        public void UpdateStatus(OrderStatus status)
        {
            Status = status;
        }

        public void EditOrder(List<OrderItem> updatedItems)
        {
            if (updatedItems == null || updatedItems.Count == 0)
                throw new ArgumentException("Order must contain at least one item.");

            Items = updatedItems;
            CalculateTotal();
        }

        private void CalculateTotal()
        {
            TotalAmount = Items.Sum(i => i.SalePrice * i.Quantity);
        }

        public override string ToString()
        {
            return $"Order [Number={OrderNumber}, Date={OrderDate}, Total={TotalAmount}, Status={Status}]";
        }
    }
}
