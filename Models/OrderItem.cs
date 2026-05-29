using System;
using System.Collections.Generic;
using System.Text;

namespace FoodDeliveryApp.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; }
        public int Quantity { get; set; }

        //calculates amount of OrderItem
        public decimal Subtotal => Product.Price * Quantity;

        //constructor that accepts any IProduct + quantity
        //also validates for <= 0 quantity
        public OrderItem(Product product, int quantity)
        {
            Product = product ?? throw new ArgumentNullException(nameof(product));
            Quantity = quantity > 0 ? quantity : throw new ArgumentException("Quantity must be positive");
        }

        public OrderItem() { }
    }
}
