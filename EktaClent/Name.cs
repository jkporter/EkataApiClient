using System;
using System.Collections.Generic;
using System.Text;

namespace EktaClent
{
    public class PII
    {
        public string Name { get; set; }

        public string Firstname { get; set; }

        public string Lastname { get; set; }

        public Address Address { get; set; }

        public string Phone { get; set; }

        public string EmailAddress { get; set; }

    }

    public class Address
    {
        public string CountryCode { get; set; }

        public string City { get; set; }

        public string StreetLine2 { get; set; }

        public string StreetLine1 { get; set; }

        public string PostalCode { get; set; }

        public string StateCode { get; set; }
    }
}
