using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace FoodDeliveryApp.Models
{
    public class User : Account
    {
        public string CPF { get; set; }

        // Main constructor
        public User(string name, string password, string email, string phoneNumber, Address address, string cpf)
            : base(name, password, email, phoneNumber, address)
        {
            CPF = cpf;
        }

        // Alt constructor (null address)
        public User(string name, string password, string email, string phoneNumber, string cpf)
            : this(name, password, email, phoneNumber, null, cpf) { }

        public User() { }

        // Implement abstract method
        public override string GetDocumentNumber() => $"CPF: {CPF}";

        // Override virtual method
        public override string GetAccountType() => "Customer";
    }
}