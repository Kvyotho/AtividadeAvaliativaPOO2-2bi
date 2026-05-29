using FoodDeliveryApp.Data;
using FoodDeliveryApp.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;

namespace FoodDeliveryApp.Forms
{
    public partial class RegisterForm : Form
    {
        private readonly LoginService _loginService;
        private readonly FoodDeliveryDbContext _db;

        public RegisterForm(LoginService loginService, FoodDeliveryDbContext db)
        {
            InitializeComponent();
            _loginService = loginService;
            _db = db;
            lblDocument.Text = "CPF:";
        }

        //changes from cpf to cnpj to register a restaurant
        private void chkIsRestaurant_CheckedChanged(object sender, EventArgs e)
        {
            lblDocument.Text = chkIsRestaurant.Checked ? "CNPJ:" : "CPF:";
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                if (chkIsRestaurant.Checked)
                    _loginService.RegisterRestaurant(txtName.Text, txtPassword.Text, txtEmail.Text, txtPhone.Text, txtDocument.Text);
                else
                    _loginService.RegisterUser(txtName.Text, txtPassword.Text, txtEmail.Text, txtPhone.Text, txtDocument.Text);

                MessageBox.Show("Registration successful!");
                var loginForm = new LoginForm(_loginService, _db);
                loginForm.Show();
                this.Close();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}