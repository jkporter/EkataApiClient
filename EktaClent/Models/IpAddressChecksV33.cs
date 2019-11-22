using System.Runtime.Serialization;

namespace EkataClient.Models
{
    [DataContract]
    public class IpAddressChecksV33
    {
        [DataMember(Name = "error")]
        public string Error { get; set; }

        [DataMember(Name = "warnings")]
        public string[] Warnings { get; set; }

        [DataMember(Name = "is_valid")]
        public bool? IsValid { get; set; }

        [DataMember(Name = "proxy_risk")]
        public bool? ProxyRisk { get; set; }

        [DataMember(Name = "geolocation")]
        public IPGeolocation Geolocation { get; set; }

        [DataMember(Name = "match_to_primary_name")]
        public string MatchToPrimaryName { get; set; }

        [DataMember(Name = "match_to_secondary_name")]
        public string MatchToSecondaryName { get; set; }

        [DataMember(Name = "distance_from_primary_address")]
        public int? DistanceFromPrimaryAddress { get; set; }

        [DataMember(Name = "distance_from_secondary_address")]
        public int? DistanceFromSecondaryAddress { get; set; }

        [DataMember(Name = "distance_from_primary_phone")]
        public int? DistanceFromPrimaryPhone { get; set; }

        [DataMember(Name = "distance_from_secondary_phone")]
        public int? DistanceFromSecondaryPhone { get; set; }
    }
}