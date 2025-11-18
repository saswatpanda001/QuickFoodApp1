using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RestaurantAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace RestaurantAPI.Models
{
    public class RestaurantDbContext : DbContext
    {
        public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Food> Foods { get; set; }
        public DbSet<Order> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {


            modelBuilder.Entity<User>()
               .HasIndex(u => u.Email)
               .IsUnique();

            // Username must be UNIQUE
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // PhoneNumber must be UNIQUE
            modelBuilder.Entity<User>()
                .HasIndex(u => u.PhoneNumber)
                .IsUnique();

            // Username minimum length CHECK constraint
            modelBuilder.Entity<User>()
                .HasCheckConstraint("CK_User_UsernameLength",
                    "LEN(Username) >= 4");

            // Password minimum length CHECK constraint
            modelBuilder.Entity<User>()
                .HasCheckConstraint("CK_User_PasswordLength",
                    "LEN(Password) >= 4");
            
            modelBuilder.Entity<User>()
                .HasCheckConstraint("CK_User_Role", "[Role] IN ('Admin', 'User')");


            // Configure Order relationships
            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Food)
                .WithMany()
                .HasForeignKey(o => o.FoodId);

            // Configure decimal precision for Price and TotalPrice
            modelBuilder.Entity<Food>()
                .Property(f => f.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalPrice)
                .HasColumnType("decimal(18,2)");



           




































        }
    }
}
