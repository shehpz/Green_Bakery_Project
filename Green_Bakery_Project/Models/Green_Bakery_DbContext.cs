using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using Green_Bakery_Project.Models.Account;
using Green_Bakery_Project.Models.Shop;

namespace Green_Bakery_Project.Models
{
    public class Green_Bakery_DbContext : DbContext
    {
        static Green_Bakery_DbContext()
        {
            // The existing database schema is updated explicitly; skip stale Code First model-hash checks.
            Database.SetInitializer<Green_Bakery_DbContext>(null);
        }

        public Green_Bakery_DbContext() : base("name=Green_BakeryDB")
        {
        }
        public DbSet<User> UsersTable { get; set; }
        public DbSet<Admin> AdminsTable { get; set; }
        public DbSet<Product> ProductsTable { get; set; }
        public DbSet<Order> OrdersTable { get; set; }
        public DbSet<OrderProduct> ProductOrders { get; set; }

    }
}