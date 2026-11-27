using System;

namespace AirlineTicketingBasic.Models
{
    public class Airport : BaseEntity
    {
        private string _iataCode = string.Empty;
        private string _name = string.Empty;
        private string _city = string.Empty;
        private string _country = string.Empty;

        public string IataCode
        {
            get => _iataCode;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length != 3)
                    throw new ArgumentException("Код IATA повинен містити рівно 3 символи.");
                _iataCode = value.Trim().ToUpperInvariant();
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Назва аеропорту не може бути порожньою.");
                _name = value.Trim();
            }
        }

        public string City
        {
            get => _city;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Місто аеропорту не може бути порожнім.");
                _city = value.Trim();
            }
        }

        public string Country
        {
            get => _country;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Країна аеропорту не може бути порожньою.");
                _country = value.Trim();
            }
        }

        public Airport(int id, string iataCode, string name, string city, string country)
            : base(id)
        {
            IataCode = iataCode;
            Name = name;
            City = city;
            Country = country;
        }

        public override string ToString() => $"{City} ({IataCode}) - {Name}";
    }
}