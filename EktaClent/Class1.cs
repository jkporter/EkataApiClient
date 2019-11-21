using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Humanizer;
using NodaTime;

namespace EktaClent
{
    public class Client
    {
        private HttpClient httpClient;

        public Task<object> IdentityCheckAsync(string transactionId = null,
            LocalDateTime? transactionTime = null,
            LocalDate? transactionDate = null,
            PII primary = null,
            PII secondary = null,
            IPAddress ipAddress = null,
            CancellationToken cancellationToken = default
        )
        {

            var tuples = ToTuples(
                (nameof(transactionId), transactionId),
                (nameof(transactionTime), transactionTime),
                (nameof(transactionDate), transactionDate),
                (nameof(primary), primary),
                (nameof(secondary), secondary),
                (nameof(ipAddress), ipAddress));

            return MakeRequestAsync<object>("/3.3/identity_check", tuples, cancellationToken);
        }

        public Task<object> PhoneIntelligenceAsync(string phone = null, string countryHint = null, CancellationToken cancellationToken = default)
        {
            var tuples = ToTuples((nameof(phone), phone), ("phone.country_hint", countryHint));
            return MakeRequestAsync<object>("/3.0/phone_intel", tuples, cancellationToken);
        }



        private async Task<T> MakeRequestAsync<T>(string baseUri, IEnumerable<(string Name, string Value)> tuples, CancellationToken cancellationToken =default)
        {
            var response = await httpClient.GetAsync(baseUri, cancellationToken);
            response.Content.
        }

        IEnumerable<(string Name, string Value)> ToTuples(params (string Name, object Value)[] queryParameters)
        {
            return ToTuples(null, queryParameters)
                .OrderBy(t => t.Name, new T());
        }

        private class T : Comparer<string>
        {
            public override int Compare(string x, string y)
            {
                if (x.StartsWith("primary.") && y.StartsWith("secondary.") || x.StartsWith("secondary.") && y.StartsWith("primary."))
                    return x.Split('.').Length - y.Split('.').Length;
                
                return 0;
            }
        }

        IEnumerable<(string Name, string Value)> ToTuples(string prefix, params (string Name, object Value)[] queryParameters)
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
                        var tuples = ToTuples(name,
                            queryParameter.Value.GetType().GetProperties()
                                .Select(p => (p.Name, p.GetValue(queryParameter.Value))).ToArray());
                        foreach (var tuple in tuples)
                            yield return tuple;
                        break;
                }
            }
        }

        private string Serialize(IEnumerable<(string Name, string Value)> tuples)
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

        private string ByteSerialize(IEnumerable<byte> input)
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

    }
}
