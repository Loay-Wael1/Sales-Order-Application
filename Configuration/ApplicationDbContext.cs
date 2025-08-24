using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Sales_Order_Application.Models;

namespace Sales_Order_Application.Configuration
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Person> Persons { get; set; }
        public DbSet<Company> Companies { get; set; }

        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var constr = new ConfigurationBuilder()
                .AddJsonFile("Configuration/appsettings.json")
                .Build();

            optionsBuilder.UseSqlServer(constr.GetSection("ConSTR").Value);

            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Customer (TPH Inheritance)
            modelBuilder.Entity<Customer>()
                .HasDiscriminator<string>("CustomerType")
                .HasValue<Person>("Person")
                .HasValue<Company>("Company");

            // Payment (TPH Inheritance)
            modelBuilder.Entity<Payment>()
                .HasDiscriminator<string>("PaymentType")
                .HasValue<CashPayment>("Cash")
                .HasValue<CreditPayment>("Credit")
                .HasValue<CheckPayment>("Check");

            // Payment extra constraints
            modelBuilder.Entity<CreditPayment>()
                .Property(cp => cp.CardNumber)
                .HasMaxLength(50);

            modelBuilder.Entity<CheckPayment>()
                .Property(ch => ch.CheckNumber)
                .HasMaxLength(50);

            // Order -> OrderItems (1 -> Many)
            // Cascade Delete
            modelBuilder.Entity<Order>()
                .HasMany(o => o.Items)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Order -> Transactions (1 -> Many)
            // Cascade Delete
            modelBuilder.Entity<Order>()
                .HasMany(o => o.Transactions)
                .WithOne(t => t.Order)
                .HasForeignKey(t => t.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Transaction -> Payment (1 -> 1)
            //  Important: No Cascade here to avoid multiple cascade paths
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Payment)
                .WithMany() // Assuming Payment can be used in multiple Transactions
                .HasForeignKey(t => t.PaymentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Product -> StockItems (1 -> Many)
            
            modelBuilder.Entity<StockItem>()
                .HasOne(si => si.Product)
                .WithMany(p => p.StockItems)
                .HasForeignKey(si => si.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Stock -> StockItems (1 -> Many)
             
            modelBuilder.Entity<StockItem>()
                .HasOne(si => si.Stock)
                .WithMany(s => s.StockItems)
                .HasForeignKey(si => si.StockId)
                .OnDelete(DeleteBehavior.Cascade);

            // Order: Unique Index on OrderNumber
            modelBuilder.Entity<Order>()
                .HasIndex(o => o.OrderNumber)
                .IsUnique();

            // StockItem: Unique constraint (ProductId + StockId)
            modelBuilder.Entity<StockItem>()
                .HasIndex(si => new { si.ProductId, si.StockId })
                .IsUnique();
        }

    }
}