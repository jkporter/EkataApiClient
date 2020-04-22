using Microsoft.Extensions.Options;

namespace EkataClient
{
    public class EkataApiOptions : IOptions<EkataApiOptions>
    {
        public const string USWestBaseUrl = "https://api.ekata.com";

        public const string USWestBaseUrl2 = "https://us-west.api.ekata.com/";

        public const string EUCentralBaseUrl = "https://eu-central.api.ekata.com/";

        public string BaseUrl { get; set; }

        public string AddressValidationApiKey { get; set; }

        public string PhoneIntelligenceApiKey { get; set; }

        public string NameCheckApiKey { get; set; }

        public string ReversePhoneApiKey { get; set; }

        public string ReverseEmailApiKey { get; set; }

        public string ReverseAddressApiKey { get; set; }

        public string IdentityCheckApiKey { get; set; }

        public string TransactionRiskApiKey { get; set; }
        public EkataApiOptions Value => this;
    }
}
