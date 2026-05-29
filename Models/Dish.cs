using FoodDeliveryApp.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace FoodDeliveryApp.Models
{
    public class Dish : Product
    {
        public DishType Type { get; set; }
        public override string GetCategory() => $"Dish: {Type}";

        //constructor
        public Dish( string Name, decimal Price, string Description, DishType type)
            : base(Name, Price, Description)
        {
            this.Type = type;
        }

        public Dish() { }
    }
}

