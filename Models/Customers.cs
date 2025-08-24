using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sales_Order_Application.Models
{
    // Customers Manager (Not Entity - Utility class for business logic)
    public class Customers
    {
        private readonly List<Customer> _customers = new();

        public void AddCustomer(Customer customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            _customers.Add(customer);
        }

        public List<Customer> GetAllCustomers() => _customers;

        public Customer? FindById(int id) => _customers.FirstOrDefault(c => c.Id == id);

        public List<Customer> FindByName(string name) =>
            _customers.Where(c => c.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();

        public List<Order> GetOrdersForCustomer(int customerId) =>
            _customers.FirstOrDefault(c => c.Id == customerId)?.Orders?.ToList() ?? new List<Order>();
    }



}
