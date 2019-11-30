namespace EkataClient.Models
{
    public class PhoneIntelligenceResponse
    {
        public string Id { get; set; }

        public string PhoneNumber { get; set; }

        public bool? IsValid { get; set; }

        public string CountryCallingCode { get; set; }

        public string CountryCode { get; set; }

        public string CountryName { get; set; }

        //public LineType? LineType { get; set; }

        public string Carrier { get; set; }

        //public bool? IsPrePaid { get; set; }

        //public string[] Warnings { get; set; }
    }
}
