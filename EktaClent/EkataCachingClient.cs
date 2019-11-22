using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EkataClient.Models;
using Humanizer;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using NodaTime;

namespace EkataClient
{
    public class EkataCachingClient : EkataClient
    {
        private readonly HttpClient _httpClient;
        private readonly IDistributedCache _cache;
        private readonly JsonSerializer _serializer;

        public Uri BaseUri = new Uri("https://api.ekata.com");

        public EkataCachingClient(HttpClient httpClient, IDistributedCache cache):base(httpClient)
        {
            _httpClient = httpClient;
            _cache = cache;
            _serializer = new JsonSerializer
            {
                ContractResolver = new UnderscorePropertyContractResolver()
            };
        }

        public virtual Task<object> IdentityCheckAsync(string apiKey, string transactionId = null,
            LocalDateTime? transactionTime = null,
            LocalDate? transactionDate = null,
            PII primary = null,
            PII secondary = null,
            IPAddress ipAddress = null,
            CancellationToken cancellationToken = default,
            params (string Name, object Value)[] customParameters
        )
        {
            var queryParameters = ToTuples(
                (nameof(apiKey), apiKey),
                (nameof(transactionId), transactionId),
                (nameof(transactionTime), transactionTime),
                (nameof(transactionDate), transactionDate),
                (nameof(primary), primary),
                (nameof(secondary), secondary),
                (nameof(ipAddress), ipAddress));

            var passThroughParameters = ToTuples(customParameters);

            return MakeRequestAsync<object>("/3.3/identity_check", queryParameters, passThroughParameters, cancellationToken);
        }

        public virtual Task<PhoneIntelligenceResponse> PhoneIntelligenceAsync(string apiKey, Phone phone = null, CancellationToken cancellationToken = default, params (string Name, object Value)[] customParameters)
        {
            var queryParameters = ToTuples((nameof(apiKey), apiKey), (nameof(phone), phone));
            var passThroughParameters = ToTuples(customParameters);

            return MakeRequestAsync<PhoneIntelligenceResponse>("/3.0/phone_intel", queryParameters, passThroughParameters, cancellationToken);
        }
        
        private class PiiParameterOrder : Comparer<string>
        {
            public override int Compare(string x, string y)
            {
                if (x.StartsWith("primary.") && y.StartsWith("secondary.") || x.StartsWith("secondary.") && y.StartsWith("primary."))
                    return x.Split('.').Length - y.Split('.').Length;

                return 0;
            }
        }

        private async Task<T> MakeRequestAsync<T>(string path, string apiKey, IEnumerable<(string Name, string Value)> queryParameters, IEnumerable<(string Name, string Value)> passThroughParameters = null, CancellationToken cancellationToken = default)
        {
            
            var cached = await _cache.GetAsync("", cancellationToken);

            return await base.MakeRequestAsync(path, apiKey, queryParameters, passThroughParameters)
                .ConfigureAwait(false);


        }

        static IEnumerable<(string Name, string Value)> ToTuples(params (string Name, object Value)[] queryParameters)
        {
            return ToTuples(null, queryParameters)
                .OrderBy(t => t.Name, new PiiParameterOrder());
        }

        static IEnumerable<(string Name, string Value)> ToTuples(string prefix, params (string Name, object Value)[] queryParameters)
        {
            foreach (var queryParameter in queryParameters)
            {
                if (queryParameter.Item2 == null)
                    continue;

                var name = (prefix == null ? string.Empty : prefix + ".") + queryParameter.Name.Underscore();

                switch (queryParameter.Value)
                {
                    case string s:
                        yield return (name, s);
                        break;
                    case IPAddress ipAddress:
                        yield return (name, ipAddress.ToString());
                        break;
                    case LocalDateTime time:
                        yield return (name, time.ToString("yyyy-MM-dd hh:mm", null));
                        break;
                    case LocalDate date:
                        yield return (name, date.ToString("yyyy-MM-dd", null));
                        break;
                    default:
                        if (queryParameter.Value is Phone)
                            yield return (name, queryParameter.Value.ToString());

                        var tuples = ToTuples(name,
                            queryParameter.Value.GetType().GetProperties()
                                .Select(p => (p.Name, p.GetValue(queryParameter.Value))).ToArray());
                        foreach (var tuple in tuples)
                            yield return tuple;
                        break;
                }
            }
        }

        static string ByteSerialize(IEnumerable<byte> input)
        {
            var output = new StringBuilder();
            foreach (var b in input)
            {
                if (b == 0x20)
                    output.Append('+');
                else if (b == 0x2A)
                    output.Append('*');
                else if (b == 0x2D)
                    output.Append('-');
                else if (b == 0x2E)
                    output.Append('.');
                else if (b >= 0x30 && b <= 0x39 || b >= 0x41 && b <= 0x5A || b == 0x5F || b >= 0x61 && b <= 0x7A)
                    output.Append((char) b);
                else
                    output.Append($"%{b:X2}");
            }

            return output.ToString();
        }
        
        static string Serialize(IEnumerable<(string Name, string Value)> tuples)
        {
            var encoding = Encoding.UTF8;
            var output = new StringBuilder();

            var first = true;
            foreach (var tuple in tuples)
            {
                var name = ByteSerialize(encoding.GetBytes(tuple.Name));
                var value = ByteSerialize(encoding.GetBytes(tuple.Value));

                if (first)
                    first = false;
                else
                    output.Append('&');

                output.Append($"{name}={value}");
            }

            return output.ToString();
        }
    }
}
