using System.Collections.Generic;

namespace EkataClient.Models
{
    public class IdentityCheckResponse
    {
        public Dictionary<string, object> Request { get; set; }

        public PhoneChecksV33 PrimaryPhoneChecks { get; set; }

        public PhoneChecksV33 SecondaryPhoneChecks { get; set; }

        public AddressChecksV33Primary PrimaryAddressChecks { get; set; }

        public AddressChecksV33Secondary SecondaryAddressChecks { get; set; }

        public EmailAddressChecksV33 PrimaryEmailCheck { get; set; }

        public EmailAddressChecksV33 SecondaryEmailCheck { get; set; }

        public IpAddressChecksV33 IpAddressCheck { get; set; }

        public int? IdentityCheckScore { get; set; }
    }
}