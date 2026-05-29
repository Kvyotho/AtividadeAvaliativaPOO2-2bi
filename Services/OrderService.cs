using System;
using System.Collections.Generic;
using System.Text;
using FoodDeliveryApp.Data;
using FoodDeliveryApp.Models;
using FoodDeliveryApp.Enums;
using Microsoft.EntityFrameworkCore;

namespace FoodDeliveryApp.Services
{
    public class OrderService
    {
        private readonly FoodDeliveryDbContext _db;

        public OrderService(FoodDeliveryDbContext db)
        {
            _db = db;
        }

        public Order CreateOrder(User user, Restaurant restaurant, PaymentMethodType paymentMethod)
        {
            var order = new Order(user, restaurant, paymentMethod);
            _db.Orders.Add(order);
            _db.SaveChanges();
            return order;
        }

        public OrderItem AddItem(int orderId, int productId, int quantity)
        {
            var order = _db.Orders
                .Include(o => o.Items)
                .FirstOrDefault(o => o.Id == orderId)
                ?? throw new InvalidOperationException("Order not found.");

            if (order.Status != OrderStatus.Draft)
                throw new InvalidOperationException("Cannot modify an order that is not in Draft.");

            var product = _db.Products.FirstOrDefault(p => p.Id == productId)
                ?? throw new InvalidOperationException("Product not found.");

            // If the same product is already in the order, just bump the quantity
            var existing = order.Items.FirstOrDefault(i => i.ProductId == productId);
            if (existing is not null)
            {
                existing.Quantity += quantity;
                _db.SaveChanges();
                return existing;
            }

            var item = new OrderItem(product, quantity);
            item.ProductId = product.Id; //db error fix
            item.OrderId = orderId; //db error fix
            order.Items.Add(item);
            _db.SaveChanges();
            return item;
        }

        public decimal CalculateTotal(int orderId)
        {
            var order = _db.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefault(o => o.Id == orderId)
                ?? throw new InvalidOperationException("Order not found.");

            return order.TotalAmount;
        }

        public Order FinishOrder(int orderId)
        {
            var order = _db.Orders
                .Include(o => o.Items)
                .FirstOrDefault(o => o.Id == orderId)
                ?? throw new InvalidOperationException("Order not found.");

            if (!order.Items.Any())
                throw new InvalidOperationException("Cannot finish an empty order.");

            if (order.Status != OrderStatus.Draft)
                throw new InvalidOperationException("Order is not in Draft status.");

            order.Status = OrderStatus.Pending;
            _db.SaveChanges();
            return order;
        }

        public Order CancelOrder(int orderId)
        {
            var order = _db.Orders.FirstOrDefault(o => o.Id == orderId)
                ?? throw new InvalidOperationException("Order not found.");

            if (order.Status == OrderStatus.Completed || order.Status == OrderStatus.Finished)
                throw new InvalidOperationException("Cannot cancel a completed or finished order.");

            order.Status = OrderStatus.Cancelled;
            _db.SaveChanges();
            return order;
        }

        public Order GetOrderWithItems(int orderId)
        {
            return _db.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefault(o => o.Id == orderId)
                ?? throw new InvalidOperationException("Order not found.");
        }
    }
}