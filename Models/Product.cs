using System;
using System.Collections.Generic;
using System.Text;

namespace FoodDeliveryApp.Models
{
    public abstract class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }

        public int RestaurantId { get; set; }
        public Restaurant Restaurant { get; set; } = null!;

        //base constructor
        protected Product(string name, decimal price, string description)
        {
            Name = name;
            Price = price >= 0 ? price : 0;
            Description = description;
        }

        protected Product() { }

        // method to get category
        public abstract string GetCategory();

        // string display name+price
        public virtual string GetDisplayText() => $"{Name} - ${Price}";
    }

}