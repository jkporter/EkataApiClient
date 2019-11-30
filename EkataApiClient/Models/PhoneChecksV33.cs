using System.Runtime.Serialization;

namespace EkataClient.Models
{
    [DataContract]
    public class PhoneChecksV33
    {
        public PhoneChecksV33Error? Error { get; set; }

        public string[] Warnings { get; set; }

        public bool? IsValid { get; set; }

        public string CountryCode { get; set; }

        public bool? IsCommercial { get; set; }

        public LineType LineType { get; set; }

        public string Carrier { get; set; }

        public bool? IsPrepaid { get; set; }

        public string MatchToName { get; set; }

        public string MatchToAddress { get; set; }

        public EcommerceSubscriber Subscriber { get; set; }
    }
}