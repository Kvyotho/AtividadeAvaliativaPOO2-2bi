using FoodDeliveryApp.Data;
using FoodDeliveryApp.Enums;
using FoodDeliveryApp.Models;
using FoodDeliveryApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FoodDeliveryApp.Forms
{
    public partial class UserDashboard : Form
    {
        private readonly User _user;
        private readonly RestaurantService _restaurantService;
        private readonly OrderService _orderService;
        private readonly LoginService _loginService;
        private readonly FoodDeliveryDbContext _db;
        private Order? _currentOrder;

        public UserDashboard(User user, RestaurantService restaurantService, OrderService orderService,
            LoginService loginService, FoodDeliveryDbContext db)
        {
            InitializeComponent();
            _user = user;
            _restaurantService = restaurantService;
            _orderService = orderService;
            _loginService = loginService;
            _db = db;

            lblWelcome.Text = $"Welcome, {user.Name}!";
            LoadRestaurants();
        }

        private void LoadRestaurants()
        {
            var restaurants = _restaurantService.ListAll();
            listBoxRestaurants.DataSource = restaurants;
            listBoxRestaurants.DisplayMember = "Name";
        }

        private void listBoxRestaurants_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxRestaurants.SelectedItem is not Restaurant selected) return;

            var products = _restaurantService.ListProducts(selected.Id);
            listBoxProducts.DataSource = products;
            listBoxProducts.DisplayMember = "Name";
        }

        private void btnAddToOrder_Click(object sender, EventArgs e)
        {
            if (listBoxRestaurants.SelectedItem is not Restaurant restaurant)
            {
                MessageBox.Show("Please select a restaurant.");
                return;
            }

            if (listBoxProducts.SelectedItem is not Product product)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            if (_currentOrder is null)
                _currentOrder = _orderService.CreateOrder(_user, restaurant, PaymentMethodType.Pix);

            _orderService.AddItem(_currentOrder.Id, product.Id, 1);
            lblOrderTotal.Text = $"Total: {_orderService.CalculateTotal(_currentOrder.Id):C}";
            MessageBox.Show($"{product.Name} added to order!");
            RefreshOrderList();
        }

        private void btnFinishOrder_Click(object sender, EventArgs e)
        {
            if (_currentOrder is null)
            {
                MessageBox.Show("No active order.");
                return;
            }

            var total = _orderService.CalculateTotal(_currentOrder.Id);
            var confirm = MessageBox.Show($"Total: {total:C}. Confirm order?", "Confirm", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                _orderService.FinishOrder(_currentOrder.Id);
                MessageBox.Show("Order placed successfully!");
                _currentOrder = null;
                lblOrderTotal.Text = "Total: -";
                listBoxProducts.DataSource = null;
                RefreshOrderList();
            }
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            if (_currentOrder is null)
            {
                MessageBox.Show("No active order.");
                return;
            }

            var confirm = MessageBox.Show("Cancel current order?", "Confirm", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                _orderService.CancelOrder(_currentOrder.Id);
                _currentOrder = null;
                lblOrderTotal.Text = "Total: -";
                MessageBox.Show("Order cancelled.");
                RefreshOrderList();
            }
        }

        private void RefreshOrderList()
        {
            if (_currentOrder is null) //prevents crash if order is null (such as cancel order + refresh)
            {
                listBoxOrderItems.DataSource = null;
                return;
            }

            var order = _orderService.GetOrderWithItems(_currentOrder.Id); //main function
            listBoxOrderItems.DataSource = null;
            listBoxOrderItems.DataSource = order.Items
                .Select(i => $"{i.Product.Name} x{i.Quantity}  {i.Subtotal:C}")
                .ToList();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var results = string.IsNullOrWhiteSpace(txtSearch.Text)
                ? _restaurantService.ListAll()
                : _restaurantService.SearchRestaurants(txtSearch.Text);

            listBoxRestaurants.DataSource = results;
            listBoxRestaurants.DisplayMember = "Name";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var loginForm = new LoginForm(_loginService, _db);
            loginForm.Show();
            this.Close();
        }
    }
}