using System.Runtime.Serialization;

namespace EkataClient.Models
{
    [DataContract]
    public class AddressCheckResponse
    {
        [DataMember(Name = "error")]
        public string Error { get; set; }

        [DataMember(Name = "warnings")]
        public string[] Warnings { get; set; }

        [DataMember(Name = "is_valid")]
        public bool? IsValid { get; set; }

        [DataMember(Name = "input_completeness")]
        public string InputCompleteness { get; set; }

        [DataMember(Name = "match_to_name")]
        public string MatchToName { get; set; }

        [DataMember(Name = "resident")]
        public EcommerceResident Resident { get; set; }

        [DataMember(Name = "is_commercial")]
        public bool? IsCommercial { get; set; }

        [DataMember(Name = "is_forwarder")]
        public bool? IsForwarded { get; set; }

        [DataMember(Name = "type")]
        public string Type { get; set; }

        [DataMember(Name = "distance_from_primary_address")]
        public int? DistanceFromPrimaryAddress { get; set; }

        [DataMember(Name = "linked_to_primary_resident")]
        public bool? IsLinkedToPrimaryResident { get; set; }
    }

    public class AddressChecksV33Primary : AddressCheckResponse
    {

    }

    public class AddressChecksV33Secondary : AddressCheckResponse
    {

    }


}