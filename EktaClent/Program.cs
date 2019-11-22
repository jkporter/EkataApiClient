using System.Net.Http;

namespace EkataClient
{
    class Program
    {
        static void Main(string[] args)
        {
            var c = new EkataClient(new HttpClient());

            var s = c.PhoneIntelligenceAsync("5b1d629a6a874deeb86ef6f4cbcdf260", new Phone("2069735100")).GetAwaiter().GetResult();
        }
    }
}
