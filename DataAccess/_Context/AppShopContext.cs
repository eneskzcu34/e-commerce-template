using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Threading.Tasks;
using Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DataAccess._Context
{
    public class AppShopContext : IdentityDbContext<AppUser, AppRole, string>
    {
        public AppShopContext(DbContextOptions<AppShopContext> options) : base(options)
        {

        }
        DbSet<Product> Products { get; set; }
        DbSet<Category> Categories { get; set; }
        DbSet<Order> Orders { get; set; }
        DbSet<OrderItem> OrderItems { get; set; }
        DbSet<Cart> Carts { get; set; }
        DbSet<CartItem> CartItems { get; set; }
        DbSet<Address> Addresses { get; set; }
        DbSet<Payment> Payments { get; set; }
    }
}