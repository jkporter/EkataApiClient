using System.Text.Json;
using Humanizer;

namespace EkataApiClient
{
    public partial class EkataApiClient
    {
        internal class UnderscoreNamingPolicy : JsonNamingPolicy
        {
            public override string ConvertName(string name) => name.Underscore();
        }
    }
}
