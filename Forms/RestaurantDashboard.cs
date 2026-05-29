using FoodDeliveryApp.Data;
using FoodDeliveryApp.Enums;
using FoodDeliveryApp.Forms;
using FoodDeliveryApp.Models;
using FoodDeliveryApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FoodDeliveryApp.Forms;

public partial class RestaurantDashboard : Form
{
    private readonly Restaurant _restaurant;
    private readonly RestaurantService _restaurantService;
    private readonly LoginService _loginService;
    private readonly FoodDeliveryDbContext _db;

    public RestaurantDashboard(Restaurant restaurant, RestaurantService restaurantService,
        LoginService loginService, FoodDeliveryDbContext db)
    {
        InitializeComponent();
        _restaurant = restaurant;
        _restaurantService = restaurantService;
        _loginService = loginService;
        _db = db;

        lblWelcome.Text = $"Welcome, {restaurant.Name}!";
        LoadProducts();
    }

    private void LoadProducts()
    {
        var products = _restaurantService.ListProducts(_restaurant.Id);
        listBoxProducts.DataSource = products;
        listBoxProducts.DisplayMember = "Name";
    }

    private void btnAddDish_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtProductName.Text) ||
            string.IsNullOrWhiteSpace(txtProductPrice.Text) ||
            string.IsNullOrWhiteSpace(txtProductDescription.Text))
        {
            MessageBox.Show("Please fill in all fields.");
            return;
        }

        if (!decimal.TryParse(txtProductPrice.Text, out decimal price))
        {
            MessageBox.Show("Invalid price.");
            return;
        }

        var dishType = (DishType)cmbDishType.SelectedItem;
        _restaurantService.AddDish(_restaurant.Id, txtProductName.Text, price, txtProductDescription.Text, dishType);

        MessageBox.Show("Dish added!");
        ClearInputs();
        LoadProducts();
    }

    private void btnAddDrink_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtProductName.Text) ||
            string.IsNullOrWhiteSpace(txtProductPrice.Text) ||
            string.IsNullOrWhiteSpace(txtProductDescription.Text))
        {
            MessageBox.Show("Please fill in all fields.");
            return;
        }

        if (!decimal.TryParse(txtProductPrice.Text, out decimal price))
        {
            MessageBox.Show("Invalid price.");
            return;
        }

        var drinkType = (DrinkType)cmbDrinkType.SelectedItem;
        _restaurantService.AddDrink(_restaurant.Id, txtProductName.Text, price, txtProductDescription.Text, drinkType);

        MessageBox.Show("Drink added!");
        ClearInputs();
        LoadProducts();
    }

    private void ClearInputs()
    {
        txtProductName.Text = string.Empty;
        txtProductPrice.Text = string.Empty;
        txtProductDescription.Text = string.Empty;
    }

    private void btnLogout_Click(object sender, EventArgs e)
    {
        var loginForm = new LoginForm(_loginService, _db);
        loginForm.Show();
        this.Close();
    }

    private void RestaurantDashboard_Load(object sender, EventArgs e)
    {
        cmbDishType.DataSource = Enum.GetValues(typeof(DishType));
        cmbDrinkType.DataSource = Enum.GetValues(typeof(DrinkType));
    }
}