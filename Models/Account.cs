using System;
using System.Collections.Generic;
using System.Text;

namespace FoodDeliveryApp.Models
{
        public abstract class Account
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Password { get; set; }
            public string Email { get; set; }
            public string PhoneNumber { get; set; }
            public Address Address { get; set; }

            // Protected constructor for abstract class
            protected Account(string name, string password, string email, string phoneNumber, Address address)
            {
                Name = name;
                Password = password;
                Email = email;
                PhoneNumber = phoneNumber;
                Address = address;
            }

            protected Account() { }

            public abstract string GetDocumentNumber();

            public virtual string GetAccountType() => "Account";
        }
}


