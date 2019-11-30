using Humanizer;
using Newtonsoft.Json.Serialization;

namespace EkataClient
{
    public class UnderscorePropertyContractResolver : DefaultContractResolver
    {
        protected override string ResolvePropertyName(string propertyName)
        {
            return propertyName.Underscore();
        }
    }
}
