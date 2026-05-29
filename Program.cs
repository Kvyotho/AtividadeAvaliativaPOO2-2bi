using FoodDeliveryApp.Data;
using FoodDeliveryApp.Enums;
using FoodDeliveryApp.Forms;
using FoodDeliveryApp.Models;
using FoodDeliveryApp.Services;
using Microsoft.EntityFrameworkCore;

namespace FoodDeliveryApp
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            var db = new FoodDeliveryDbContext();

            //Database seeding calls
            db.Database.EnsureCreated();
            DbSeeder.Seed(db);   // comment this out if you want a clean start
            //DbSeeder.Clean(db); // uncomment to wipe everything

            var loginService = new LoginService(db);
            Application.Run(new LoginForm(loginService, db));
        }
    }
}