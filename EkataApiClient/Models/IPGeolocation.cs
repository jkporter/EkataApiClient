using System.Runtime.Serialization;

namespace EkataClient.Models
{
    public class IPGeolocation
    {
        [DataMember(Name = "postal_code")]
        public string PostalCode { get; set; }

        [DataMember(Name = "city_name")]
        public string CityName { get; set; }

        [DataMember(Name = "subdivision")]
        public string Subdivision { get; set; }

        [DataMember(Name = "country_name")]
        public string CountryName { get; set; }

        [DataMember(Name = "country_code")]
        public string CountryCode { get; set; }

        [DataMember(Name = "continent_code")]
        public string ContinentCode { get; set; }
    }
}
