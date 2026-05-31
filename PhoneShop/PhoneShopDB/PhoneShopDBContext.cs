using Phone_Website.Models;
using PhoneShop.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace PhoneShop.PhoneShopDB
{
    public class PhoneShopDBContext : DbContext
    {
        public PhoneShopDBContext(DbContextOptions<PhoneShopDBContext> options) { }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Models.Product> Products { get; set; }

        public DbSet<OrderDetails> orderDetails { get; set; }

        public DbSet<Order> orders { get; set; }

        public DbSet<Promotion> promotions { get; set; }

        public DbSet<Role> roles { get; set; }

        public DbSet<Status> statuses { get; set; }

        public DbSet<User> users { get; set; }
    }

    public class OrderDetails
    {
    }

    public class DbContextOptions<T>
    {
    }
}