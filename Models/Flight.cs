using System;
using System.Collections.Generic;

namespace AirlineTicketingBasic.Models
{
    public class Flight : BaseEntity, IComparable<Flight>
    {
        private string _flightNumber = string.Empty;
        private Airport _departureAirport;
        private Airport _arrivalAirport;
        private DateTime _departureTime;
        private int _maxSeats;
        private int _bookedSeats;
        private double _basePrice;

        public string FlightNumber
        {
            get => _flightNumber;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Номер рейсу не може бути порожнім.");
                _flightNumber = value.Trim().ToUpperInvariant();
            }
        }

        public Airport DepartureAirport
        {
            get => _departureAirport;
            set => _departureAirport = value ?? throw new ArgumentNullException(nameof(value));
        }

        public Airport ArrivalAirport
        {
            get => _arrivalAirport;
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(value));
                if (_departureAirport != null && value.IataCode == _departureAirport.IataCode)
                    throw new ArgumentException("Аеропорт призначення не може збігатися з аеропортом вильоту.");
                _arrivalAirport = value;
            }
        }

        public DateTime DepartureTime
        {
            get => _departureTime;
            set => _departureTime = value;
        }

        public int MaxSeats
        {
            get => _maxSeats;
            set
            {
                if (value <= 0 || value > 850)
                    throw new ArgumentException("Кількість місць має бути в межах від 1 до 850.");
                _maxSeats = value;
            }
        }

        public int BookedSeats
        {
            get => _bookedSeats;
            private set => _bookedSeats = value;
        }

        public double BasePrice
        {
            get => _basePrice;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Базова ціна квитка має бути більшою за 0.");
                _basePrice = value;
            }
        }

        public Flight(int id, string flightNumber, Airport departure, Airport arrival, DateTime departureTime, int maxSeats, double basePrice)
            : base(id)
        {
            _departureAirport = departure ?? throw new ArgumentNullException(nameof(departure));
            _arrivalAirport = arrival ?? throw new ArgumentNullException(nameof(arrival));
            FlightNumber = flightNumber;
            DepartureAirport = departure;
            ArrivalAirport = arrival;
            DepartureTime = departureTime;
            MaxSeats = maxSeats;
            BookedSeats = 0;
            BasePrice = basePrice;
        }

        public int GetAvailableSeats() => MaxSeats - BookedSeats;

        public void BookSeat()
        {
            if (GetAvailableSeats() <= 0)
                throw new InvalidOperationException($"На рейсі {FlightNumber} не залишилося вільних місць.");
            BookedSeats++;
        }

        public void ReleaseSeat()
        {
            if (BookedSeats > 0)
                BookedSeats--;
        }

        public int CompareTo(Flight? other)
        {
            if (other == null) return 1;
            return DepartureTime.CompareTo(other.DepartureTime);
        }

        public override string ToString()
        {
            return $"[{Id}] Рейс {FlightNumber} | {DepartureAirport.City} ({DepartureAirport.IataCode}) -> {ArrivalAirport.City} ({ArrivalAirport.IataCode}) | Виліт: {DepartureTime:dd.MM.yyyy HH:mm} | Вільно місць: {GetAvailableSeats()}/{MaxSeats} | Базова ціна: {BasePrice:F2} грн";
        }
    }

    public class FlightPriceComparer : IComparer<Flight>
    {
        public int Compare(Flight? x, Flight? y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;
            return x.BasePrice.CompareTo(y.BasePrice);
        }
    }
}