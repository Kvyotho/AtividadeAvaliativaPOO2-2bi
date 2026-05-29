using System;
using System.Collections.Generic;
using System.Text;

using FoodDeliveryApp.Data;
using FoodDeliveryApp.Models;

namespace FoodDeliveryApp.Services
{
    public class LoginService
    {
        private readonly FoodDeliveryDbContext _db;

        public LoginService(FoodDeliveryDbContext db)
        {
            _db = db;
        }

        public Account? Login(string email, string password)
        {
            return _db.Accounts.FirstOrDefault(a => a.Email == email && a.Password == password);
        }

        public User RegisterUser(string name, string password, string email, string phoneNumber, string cpf)
        {
            if (_db.Accounts.Any(a => a.Email == email))
                throw new InvalidOperationException("Email already in use.");

            var user = new User(name, password, email, phoneNumber, cpf);
            _db.Users.Add(user);
            _db.SaveChanges();
            return user;
        }

        public Restaurant RegisterRestaurant(string name, string password, string email, string phoneNumber, string cnpj)
        {
            if (_db.Accounts.Any(a => a.Email == email))
                throw new InvalidOperationException("Email already in use.");

            var restaurant = new Restaurant(name, password, email, phoneNumber, cnpj);
            _db.Restaurants.Add(restaurant);
            _db.SaveChanges();
            return restaurant;
        }

        public bool ValidatePassword(Account account, string password)
        {
            return account.Password == password;
        }
    }
}