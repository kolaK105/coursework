using System;

namespace AirlineTicketingBasic.Models
{
    public class Ticket : BaseEntity
    {
        private Flight _flight;
        private Passenger _passenger;
        private ServiceClass _serviceClass;
        private double _baggageWeightKg;
        private double _extraBaggageFee;
        private double _totalPrice;

        public Flight Flight
        {
            get => _flight;
            set => _flight = value ?? throw new ArgumentNullException(nameof(value));
        }

        public Passenger Passenger
        {
            get => _passenger;
            set => _passenger = value ?? throw new ArgumentNullException(nameof(value));
        }

        public ServiceClass ServiceClass
        {
            get => _serviceClass;
            set => _serviceClass = value;
        }

        public double BaggageWeightKg
        {
            get => _baggageWeightKg;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Вага багажу не може бути від'ємною.");
                _baggageWeightKg = value;
            }
        }

        public double ExtraBaggageFee
        {
            get => _extraBaggageFee;
            private set => _extraBaggageFee = value;
        }

        public double TotalPrice
        {
            get => _totalPrice;
            private set => _totalPrice = value;
        }

        public Ticket(int id, Flight flight, Passenger passenger, ServiceClass serviceClass, double baggageWeightKg, double extraBaggageFee, double totalPrice)
            : base(id)
        {
            _flight = flight ?? throw new ArgumentNullException(nameof(flight));
            _passenger = passenger ?? throw new ArgumentNullException(nameof(passenger));
            ServiceClass = serviceClass;
            BaggageWeightKg = baggageWeightKg;
            ExtraBaggageFee = extraBaggageFee;
            TotalPrice = totalPrice;
        }

        public override string ToString()
        {
            return $"Квиток №{Id} | Рейс: {Flight.FlightNumber} | Пасажир: {Passenger.FullName} | Клас: {ServiceClass} | Багаж: {BaggageWeightKg:F1} кг (доплата {ExtraBaggageFee:F2} грн) | Сума: {TotalPrice:F2} грн";
        }
    }
}
