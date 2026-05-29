using System;
using System.Collections.Generic;
using System.Text;

using FoodDeliveryApp.Data;
using FoodDeliveryApp.Models;
using FoodDeliveryApp.Enums;
using Microsoft.EntityFrameworkCore;

namespace FoodDeliveryApp.Services
{
    public class RestaurantService
    {
        private readonly FoodDeliveryDbContext _db;

        public RestaurantService(FoodDeliveryDbContext db)
        {
            _db = db;
        }

        public Restaurant CreateRestaurant(string name, string password, string email,
            string phoneNumber, string cnpj, Address? address = null)
        {
            if (_db.Accounts.Any(a => a.Email == email))
                throw new InvalidOperationException("Email already in use.");

            var restaurant = address is null
                ? new Restaurant(name, password, email, phoneNumber, cnpj)
                : new Restaurant(name, password, email, phoneNumber, address, cnpj);

            _db.Restaurants.Add(restaurant);
            _db.SaveChanges();
            return restaurant;
        }

        public Restaurant? FindRestaurant(int id)
        {
            return _db.Restaurants
                .Include(r => r.Products)
                .FirstOrDefault(r => r.Id == id);
        }

        public List<Restaurant> SearchRestaurants(string name)
        {
            return _db.Restaurants
                .Where(r => r.Name.Contains(name))
                .ToList();
        }

        public List<Restaurant> ListAll()
        {
            return _db.Restaurants.ToList();
        }

        public List<Product> ListProducts(int restaurantId)
        {
            return _db.Products
                .Where(p => p.RestaurantId == restaurantId)
                .ToList();
        }

        public Dish AddDish(int restaurantId, string name, decimal price, string description, DishType type)
        {
            var restaurant = FindRestaurant(restaurantId)
                ?? throw new InvalidOperationException("Restaurant not found.");

            var dish = new Dish(name, price, description, type);
            dish.RestaurantId = restaurantId;

            _db.Dishes.Add(dish);
            _db.SaveChanges();
            return dish;
        }

        public Drink AddDrink(int restaurantId, string name, decimal price, string description, DrinkType type)
        {
            var restaurant = FindRestaurant(restaurantId)
                ?? throw new InvalidOperationException("Restaurant not found.");

            var drink = new Drink(name, price, description, type);
            drink.RestaurantId = restaurantId;

            _db.Drinks.Add(drink);
            _db.SaveChanges();
            return drink;
        }
    }
}