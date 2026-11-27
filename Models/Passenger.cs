using System;

namespace AirlineTicketingBasic.Models
{
    public class Passenger : BaseEntity
    {
        private string _fullName = string.Empty;
        private string _passportNumber = string.Empty;
        private string _phoneNumber = string.Empty;

        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
                    throw new ArgumentException("ПІБ пасажира має містити щонайменше 3 символи.");
                _fullName = value.Trim();
            }
        }

        public string PassportNumber
        {
            get => _passportNumber;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 6)
                    throw new ArgumentException("Номер паспорта має містити щонайменше 6 символів.");
                _passportNumber = value.Trim().ToUpperInvariant();
            }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 7)
                    throw new ArgumentException("Некоректний номер телефону.");
                _phoneNumber = value.Trim();
            }
        }

        public Passenger(int id, string fullName, string passportNumber, string phoneNumber)
            : base(id)
        {
            FullName = fullName;
            PassportNumber = passportNumber;
            PhoneNumber = phoneNumber;
        }

        public override string ToString() => $"{FullName} (Паспорт: {PassportNumber}, Тел: {PhoneNumber})";
    }
}