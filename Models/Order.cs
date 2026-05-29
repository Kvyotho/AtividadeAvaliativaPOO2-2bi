using FoodDeliveryApp.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace FoodDeliveryApp.Models
{
    public class Order
    {

        public int Id { get; set; }
        public int UserId { get; set; }
        public int RestaurantId { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderStatus Status { get; set; }

        public User User { get; set; }
        public Restaurant Restaurant { get; set; }

        public PaymentMethodType PaymentMethod { get; set; }

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public decimal TotalAmount => Items.Sum(item => item.Subtotal);

        public Order(User user, Restaurant restaurant, PaymentMethodType paymentMethod)
        {
            User = user;
            UserId = user.Id;
            Restaurant = restaurant;
            RestaurantId = restaurant.Id;
            PaymentMethod = paymentMethod;
            OrderDate = DateTime.Now;
            Status = OrderStatus.Draft;
        }

        public Order() { }



        public void AddItem(OrderItem item) 
        {

            if (item == null) throw new ArgumentNullException(nameof(item)); //null validation

            var existingItem = Items.FirstOrDefault(i => i.Product.Id == item.Product.Id); //var to check if item is duplicate

            if (existingItem != null)
            {
                existingItem.Quantity += item.Quantity; //adds item quantity instead of 2x instance
            }
            else //otherwise, adds the item
            {
                Items.Add(item);
            }

        }
        public void RemoveItem(int itemId)
        {
            Items.RemoveAll(item => item.Id == itemId);
        }

    }
}
