using System;
using System.Collections.Generic;
using System.Text;

using FoodDeliveryApp.Data;
using FoodDeliveryApp.Enums;
using FoodDeliveryApp.Models;

namespace FoodDeliveryApp
{
    public static class DbSeeder
    {
        public static void Seed(FoodDeliveryDbContext db)
        {
            if (db.Restaurants.Any()) return; // already seeded, skip

            var r1 = new Restaurant("Burger House", "pass123", "burger@house.com", "11999990001", "12.345.678/0001-01");
            var r2 = new Restaurant("Pizza Palace", "pass123", "pizza@palace.com", "11999990002", "98.765.432/0001-02");
            var r3 = new Restaurant("Sushi World", "pass123", "sushi@world.com", "11999990003", "11.222.333/0001-03");

            db.Restaurants.AddRange(r1, r2, r3);
            db.SaveChanges();

            db.Dishes.AddRange(
                new Dish("Classic Burger", 25.90m, "Beef patty, lettuce, tomato", DishType.Burger) { RestaurantId = r1.Id },
                new Dish("Double Smash", 34.90m, "Double smashed beef patty", DishType.Burger) { RestaurantId = r1.Id },
                new Dish("Chicken Burger", 27.90m, "Crispy fried chicken", DishType.Burger) { RestaurantId = r1.Id },
                new Dish("Margherita", 32.00m, "Tomato, mozzarella, basil", DishType.Pizza) { RestaurantId = r2.Id },
                new Dish("Pepperoni", 36.00m, "Tomato sauce, pepperoni", DishType.Pizza) { RestaurantId = r2.Id },
                new Dish("Salmon Nigiri", 18.00m, "Fresh salmon over rice", DishType.Sushi) { RestaurantId = r3.Id },
                new Dish("Tuna Roll", 22.00m, "Tuna, cucumber, nori", DishType.Sushi) { RestaurantId = r3.Id }
            );

            db.Drinks.AddRange(
                new Drink("Coke", 7.00m, "350ml", DrinkType.Soda) { RestaurantId = r1.Id },
                new Drink("Milkshake", 14.00m, "Chocolate or vanilla", DrinkType.Shake) { RestaurantId = r1.Id },
                new Drink("Orange Juice", 9.00m, "Fresh squeezed", DrinkType.Juice) { RestaurantId = r2.Id },
                new Drink("Sparkling", 6.00m, "500ml", DrinkType.Water) { RestaurantId = r3.Id }
            );

            var u1 = new User("João Silva", "pass123", "joao@email.com", "11988880001", "123.456.789-01");
            var u2 = new User("Maria Costa", "pass123", "maria@email.com", "11988880002", "987.654.321-02");

            db.Users.AddRange(u1, u2);
            db.SaveChanges();
        }

        public static void Clean(FoodDeliveryDbContext db)
        {
            db.OrderItems.RemoveRange(db.OrderItems);
            db.Orders.RemoveRange(db.Orders);
            db.Dishes.RemoveRange(db.Dishes);
            db.Drinks.RemoveRange(db.Drinks);
            db.Users.RemoveRange(db.Users);
            db.Restaurants.RemoveRange(db.Restaurants);
            db.SaveChanges();
        }
    }
}
