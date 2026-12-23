using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Data.Entity;
using System.ComponentModel.DataAnnotations.Schema;

namespace CuuLongTea.Models
{
    public class Store : DbContext
    {
        static Store() { Database.SetInitializer<Store>(null); }
        public Store() : base("name=CuuLongTeaStore") { }

        public DbSet<Taste> Tastes { get; set; }
        public DbSet<Drink> Drinks { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderLine> OrderLines { get; set; }
    }

    public class Favorite
    {
        public int Id { get; set; }
        public int DrinkId { get; set; }
        public int CustomerId { get; set; }
    }

    public class Taste
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class Drink
    {
        public int Id { get; set; }
        public int TasteId { get; set; }
        public Taste Taste { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
        public string Photo { get; set; }
        public bool Active { get; set; }
        
    }


    public class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
    }

    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        [Column(TypeName = "datetime2")]
        public DateTime CreatedUtc { get; set; }
        public Guid RequestId { get; set; }
        public int Total { get; set; }
        public ICollection<OrderLine> Lines { get; set; } = new List<OrderLine>();

        [NotMapped]
        public string LocalTime => CreatedUtc.AddHours(7).ToString("dd/MM/yyyy  HH:mm");
    }

    public class OrderLine
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int DrinkId { get; set; }
        public string Cup { get; set; }
        public string DrinkName { get; set; }
        public int UnitPrice { get; set; }
        public int Quantity { get; set; }
        [NotMapped]
        public int Amount => UnitPrice * Quantity;
    }
}
