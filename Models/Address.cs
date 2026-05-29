using System;
using System.Collections.Generic;
using System.Text;

namespace FoodDeliveryApp.Models
{
    public class Address
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public string PostalCode {  get; set; }
        public string Country {  get; set; }

        public Address(string street, string city, string region, string postalCode, string country)
        {
            Street = street;
            City = city;
            Region = region;
            PostalCode = postalCode;
            Country = country;
        }

        public Address() { }
    }
}
