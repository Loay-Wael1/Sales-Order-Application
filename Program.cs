using Microsoft.EntityFrameworkCore;
using Sales_Order_Application.Configuration;
using Sales_Order_Application.Models;

namespace Sales_Order_Application
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n========= Sales Order Application =========");
                Console.WriteLine("1. Add Product");
                Console.WriteLine("2. Show Products");
                Console.WriteLine("3. Add Customer (Person/Company)");
                Console.WriteLine("4. Show Customers");
                Console.WriteLine("5. Create Order");
                Console.WriteLine("6. Show Orders");
                Console.WriteLine("7. Make Payment");
                Console.WriteLine("8. Show Transactions");
                Console.WriteLine("9. Show Stock");
                Console.WriteLine("0. Exit");
                Console.Write("Choose option: ");

                switch (Console.ReadLine())
                {
                    case "1": AddProduct(); break;
                    case "2": ShowProducts(); break;
                    case "3": AddCustomer(); break;
                    case "4": ShowCustomers(); break;
                    case "5": CreateOrder(); break;
                    case "6": ShowOrders(); break;
                    case "7": MakePayment(); break;
                    case "8": ShowTransactions(); break;
                    case "9": ShowStock(); break;
                    case "0": exit = true; break;
                    default: Console.WriteLine("❌ Invalid option."); break;
                }
            }
        }

        static void AddProduct()
        {
            using var db = new ApplicationDbContext();

            Console.Write("Product Name: ");
            string name = Console.ReadLine();

            Console.Write("SKU: ");
            string sku = Console.ReadLine();

            Console.Write("Price: ");
            decimal price = decimal.Parse(Console.ReadLine());

            Console.Write("Quantity: ");
            int quantity = int.Parse(Console.ReadLine());

            var product = new Product { Name = name, Sku = sku, Price = price };
            db.Products.Add(product);
            db.SaveChanges();

            // add to stock (default stock)
            var stock = db.Set<Stock>().FirstOrDefault();
            if (stock == null)
            {
                stock = new Stock { Location = "Main Warehouse" };
                db.Add(stock);
                db.SaveChanges();
            }

            db.Set<StockItem>().Add(new StockItem { ProductId = product.Id, StockId = stock.Id, Quantity = quantity });
            db.SaveChanges();

            Console.WriteLine(" Product added.");
        }

        static void ShowProducts()
        {
            using var db = new ApplicationDbContext();
            var products = db.Products.AsNoTracking().ToList();
            Console.WriteLine("\n-- Products --");
            foreach (var p in products) Console.WriteLine(p);
        }

        static void AddCustomer()
        {
            using var db = new ApplicationDbContext();

            Console.Write("Type (1=Person, 2=Company): ");
            string type = Console.ReadLine();

            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Phone: ");
            string phone = Console.ReadLine();

            Customer customer;
            if (type == "1")
            {
                Console.Write("NationalId: ");
                string nid = Console.ReadLine();
                customer = new Person { Name = name, Phone = phone, NationalId = nid };
            }
            else
            {
                Console.Write("ContactPerson: ");
                string cp = Console.ReadLine();
                customer = new Company { Name = name, Phone = phone, ContactPerson = cp };
            }

            db.Customers.Add(customer);
            db.SaveChanges();
            Console.WriteLine(" Customer added.");
        }

        static void ShowCustomers()
        {
            using var db = new ApplicationDbContext();
            var customers = db.Customers.AsNoTracking().ToList();

            Console.WriteLine("\n-- Customers --");
            foreach (var c in customers)
            {
                if (c is Person p) p.Print();
                else if (c is Company comp) comp.Print();
                else Console.WriteLine($"Customer {c.Id}: {c.Name}");
            }
        }

        static void CreateOrder()
        {
            using var db = new ApplicationDbContext();

            Console.Write("Enter Customer Id: ");
            int custId = int.Parse(Console.ReadLine());

            var customer = db.Customers.Find(custId);
            if (customer == null) { Console.WriteLine(" Customer not found."); return; }

            var items = new List<OrderItem>();
            while (true)
            {
                Console.Write("Enter Product Id (0 to finish): ");
                int pid = int.Parse(Console.ReadLine());
                if (pid == 0) break;

                var product = db.Products.Include(p => p.StockItems).FirstOrDefault(p => p.Id == pid);
                if (product == null) { Console.WriteLine(" Product not found."); continue; }

                Console.Write("Quantity: ");
                int qty = int.Parse(Console.ReadLine());

                var stockItem = db.Set<StockItem>().FirstOrDefault(si => si.ProductId == pid);
                if (stockItem == null || stockItem.Quantity < qty)
                {
                    Console.WriteLine(" Not enough stock.");
                    continue;
                }

                stockItem.Quantity -= qty;
                items.Add(new OrderItem(product, qty, product.Price));
            }

            if (items.Count > 0)
            {
                var order = new Order(customer, items);
                db.Orders.Add(order);
                db.SaveChanges();
                Console.WriteLine($" Order created. Total: {order.TotalAmount}");
            }
        }

        static void ShowOrders()
        {
            using var db = new ApplicationDbContext();
            var orders = db.Orders
                .Include(o => o.Customer)
                .Include(o => o.Items).ThenInclude(i => i.Product)
                .AsNoTracking()
                .ToList();

            Console.WriteLine("\n-- Orders --");
            foreach (var o in orders)
            {
                Console.WriteLine(o);
                foreach (var item in o.Items)
                    item.Print();
            }
        }

        static void MakePayment()
        {
            using var db = new ApplicationDbContext();

            Console.Write("Enter Order Id: ");
            int oid = int.Parse(Console.ReadLine());

            var order = db.Orders.Find(oid);
            if (order == null) { Console.WriteLine("❌ Order not found."); return; }

            Console.Write("Payment Type (1=Cash, 2=Credit, 3=Check): ");
            string type = Console.ReadLine();

            Console.Write("Amount: ");
            decimal amount = decimal.Parse(Console.ReadLine());


            Payment payment = type switch
            {
                "1" => new CashPayment { OrderId = oid, Amount = amount, Receiver = "Cashier" },
                "2" => new CreditPayment { OrderId = oid, Amount = amount, CardNumber = "1234", CardHolder = "John Doe" },  
                "3" => new CheckPayment { OrderId = oid, Amount = amount, BankName = "MyBank", CheckNumber = "CHK123" },
                _ => null
            };

            if (payment == null) return;

            db.Add(payment);
            db.SaveChanges();

            var transaction = new Transaction { OrderId = oid, PaymentId = payment.Id };
            db.Add(transaction);

            order.UpdateStatus(OrderStatus.Paid);
            db.SaveChanges();

            Console.WriteLine(" Payment added.");
        }

        static void ShowTransactions()
        {
            using var db = new ApplicationDbContext();
            var transactions = db.Set<Transaction>()
                .Include(t => t.Payment)
                .Include(t => t.Order)
                .AsNoTracking()
                .ToList();

            Console.WriteLine("\n-- Transactions --");
            foreach (var t in transactions)
                Console.WriteLine(t);
        }

        static void ShowStock()
        {
            using var db = new ApplicationDbContext();
            var stocks = db.Set<Stock>()
                .Include(s => s.StockItems).ThenInclude(si => si.Product)
                .AsNoTracking()
                .ToList();

            Console.WriteLine("\n-- Stock --");
            foreach (var stock in stocks)
            {
                Console.WriteLine($"Stock {stock.Id} - {stock.Location}");
                stock.DisplayStock();
            }
        }
    }
}
