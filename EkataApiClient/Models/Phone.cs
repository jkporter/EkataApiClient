namespace EkataClient.Models
{
    public class Phone
    {
        private readonly string _phone;

        public Phone(string value)
        {
            _phone = value;
        }

        public string CountryHint { get; set; }

        public override string ToString()
        {
            return _phone;
        }
    }
}
