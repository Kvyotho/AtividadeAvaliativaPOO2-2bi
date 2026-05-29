using FoodDeliveryApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FoodDeliveryApp.Data
{
    public class FoodDeliveryDbContext : DbContext
    {
        public DbSet<Account> Accounts { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Dish> Dishes { get; set; }
        public DbSet<Drink> Drinks { get; set; }
        public DbSet<Address> Addresses { get; set; }

        public DbSet<Product> Products { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var dbPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "FoodDelivery.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure relationships

            modelBuilder.Entity<Product>()
                .HasDiscriminator<string>("ProductType")
                .HasValue<Dish>("Dish")
                .HasValue<Drink>("Drink");

            modelBuilder.Entity<Order>()
                .HasMany(o => o.Items)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany()
                .HasForeignKey(oi => oi.ProductId);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Restaurant)
                .WithMany(r => r.Products)
                .HasForeignKey(p => p.RestaurantId);

            // Configure Address as owned entity
            // Configure Address with specific names for User
            modelBuilder.Entity<User>().OwnsOne(u => u.Address, a =>
            {
                a.Property(p => p.Street).HasColumnName("User_Street");
                a.Property(p => p.City).HasColumnName("User_City");
                a.Property(p => p.Region).HasColumnName("User_Region");
                a.Property(p => p.PostalCode).HasColumnName("User_PostalCode");
                a.Property(p => p.Country).HasColumnName("User_Country");
            });

            // Configure Address with specific names for Restaurant
            modelBuilder.Entity<Restaurant>().OwnsOne(r => r.Address, a =>
            {
                a.Property(p => p.Street).HasColumnName("Restaurant_Street");
                a.Property(p => p.City).HasColumnName("Restaurant_City");
                a.Property(p => p.Region).HasColumnName("Restaurant_Region");
                a.Property(p => p.PostalCode).HasColumnName("Restaurant_PostalCode");
                a.Property(p => p.Country).HasColumnName("Restaurant_Country");
            });

            // TPH (Table Per Hierarchy) - discriminator column
            modelBuilder.Entity<Account>()
                .HasDiscriminator<string>("AccountType")
                .HasValue<User>("User")
                .HasValue<Restaurant>("Restaurant");
        }
    }
}

