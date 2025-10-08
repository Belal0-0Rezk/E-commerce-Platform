using ECommerceApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ECommerceApp.Data
{
    public class ECommerceContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-K5NGEGR;Initial Catalog=ECommerceDB;Integrated Security=True;Trust Server Certificate=True");
        }
    }
}
