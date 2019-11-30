using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Redis;
using StackExchange.Redis;

namespace EkataClient.Test
{
    class Program
    {
        static void Main(string[] args)
        {
            IDistributedCache cache = new RedisCache(new RedisCacheOptions
            {
                ConfigurationOptions = new ConfigurationOptions
                {
                    EndPoints = { "127.0.0.1:6379" }
                }
            });

            var c = new EkataCachingClient(new HttpClient(), new EkataApiOptions
            {
                BaseUrl = EkataApiOptions.USWestBaseUrl,
                PhoneIntelligenceApiKey = "5b1d629a6a874deeb86ef6f4cbcdf260"
            }, cache);

            var s = c.PhoneIntelligenceAsync(new Phone("2069735100")).GetAwaiter().GetResult();
        }
    }
}
