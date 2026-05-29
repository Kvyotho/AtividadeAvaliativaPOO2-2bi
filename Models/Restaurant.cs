using System;
using System.Collections.Generic;
using System.Text;

namespace FoodDeliveryApp.Models
{
    public class Restaurant : Account
    {
        public string CNPJ { get; set; }
        public List<Product> Products { get; set; } = new();

        // Main constructor
        public Restaurant(string name, string password, string email, string phoneNumber, Address address, string cnpj)
            : base(name, password, email, phoneNumber, address)
        {
            CNPJ = cnpj;
        }

        // Alt constructor (null address)
        public Restaurant(string name, string password, string email, string phoneNumber, string cnpj)
            : this(name, password, email, phoneNumber, null, cnpj) { }

        public Restaurant() { }

        public override string GetDocumentNumber() => $"CNPJ: {CNPJ}";

        public override string GetAccountType() => "Restaurant";
    }
}
