using FoodDeliveryApp.Data;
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
    public partial class LoginForm : Form
    {
        private readonly LoginService _loginService;
        private readonly FoodDeliveryDbContext _db;
        public LoginForm(LoginService loginService, FoodDeliveryDbContext db)
        {
            InitializeComponent();
            _loginService = loginService;
            _db = db;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            var account = _loginService.Login(txtEmail.Text, txtPassword.Text);

            if (account is null)
            {
                MessageBox.Show("Invalid email or password.");
                return;
            }

            MessageBox.Show($"Welcome, {account.Name}!");

            var restaurantService = new RestaurantService(_db);
            var orderService = new OrderService(_db);

            Form nextForm = account is Restaurant r
                ? new RestaurantDashboard(r, restaurantService, _loginService, _db)
                : new UserDashboard((User)account, restaurantService, orderService, _loginService, _db);

            nextForm.Show();
            this.Hide();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            var registerForm = new RegisterForm(_loginService, _db);
            registerForm.Show();
            this.Hide();
        }
    }
}