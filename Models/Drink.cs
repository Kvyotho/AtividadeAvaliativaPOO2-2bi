using FoodDeliveryApp.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace FoodDeliveryApp.Models
{
    public class Drink : Product
    {
        public DrinkType Type { get; set; }
        public override string GetCategory() => $"Drink: {Type}";

        //constructor
        public Drink(string Name, decimal Price, string Description, DrinkType type)
            : base(Name, Price, Description)
        {
            Type = type;
        }

        public Drink() { }
    }
}
