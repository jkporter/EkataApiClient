using System.Net.Http;
using Dahomey.Cbor;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using StackExchange.Redis;

namespace EkataClient
{
    class Program
    {
        static void Main(string[] args)
        {
            CborOptions.Default.Registry.ConverterRegistry.RegisterConverter(typeof(bool?), new NullableBoolConverter());
            CborOptions.Default.Registry.ConverterRegistry.RegisterConverter(typeof(int?), new NullableInt32Converter());
            CborOptions.Default.Registry.ConverterRegistry.RegisterConverter(typeof(long?), new NullableInt64Converter());
            IDistributedCache  cache = new RedisCache(new RedisCacheOptions
            {
                ConfigurationOptions = new ConfigurationOptions
                {
                    EndPoints = { "127.0.0.1:6379" }
                }

            });

            var c = new EkataCachingClient(new HttpClient(), cache);

            var s = c.PhoneIntelligenceAsync("5b1d629a6a874deeb86ef6f4cbcdf260", new Phone("2069735100")).GetAwaiter().GetResult();
        }
    }
}
