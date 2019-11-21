using System;
using System.Net;
using NodaTime;

namespace EktaClent
{
    class Program
    {
        static void Main(string[] args)
        {
            var c = new Client();

            c.IdentityCheck("95285489a80b059a7f0be7147ba211f1",
                new LocalDateTime(2015, 3, 3, 12, 45),
                new LocalDate(2019, 12, 4),
                new PII()
                {
                    Name = "Waidong L Syrws",
                    Address = new Address
                    {
                        City = "Redwood City"
                    }
                }, new PII()
                {
                    Name = "Waidong L Syrws",
                    Address = new Address
                    {
                        City = "Redwood City"
                    }
                }, IPAddress.Parse("192.168.1.1"));
        }
    }
}
