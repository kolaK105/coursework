using System;
using System.Collections.Generic;
using AirlineTicketingBasic.Models;

namespace AirlineTicketingBasic.Services
{
    public class AirlineManager
    {
        public const double MaxBaggageWeightKg = 32.0;
        public const double ExtraBaggageRate = 150.0;

        private Flight[] _flights = Array.Empty<Flight>();
        private Ticket[] _tickets = Array.Empty<Ticket>();
        private int _nextFlightId = 1;
        private int _nextPassengerId = 1;
        private int _nextTicketId = 1;

        public void AddFlight(string flightNumber, Airport departure, Airport arrival, DateTime departureTime, int maxSeats, double basePrice)
        {
            foreach (Flight existing in _flights)
            {
                if (existing.FlightNumber.Equals(flightNumber.Trim(), StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException($"Рейс із номером {flightNumber} вже існує в розкладі.");
            }

            Flight flight = new Flight(_nextFlightId++, flightNumber, departure, arrival, departureTime, maxSeats, basePrice);
            Array.Resize(ref _flights, _flights.Length + 1);
            _flights[_flights.Length - 1] = flight;
        }

        public Flight[] GetAllFlights(bool sortByPrice = false)
        {
            Flight[] copy = (Flight[])_flights.Clone();
            if (sortByPrice)
                Array.Sort(copy, new FlightPriceComparer());
            else
                Array.Sort(copy);
            return copy;
        }

        public Flight[] SearchFlights(string departureCity, string arrivalCity)
        {
            Flight[] found = Array.FindAll(_flights, f =>
                f.DepartureAirport.City.Equals(departureCity.Trim(), StringComparison.OrdinalIgnoreCase) &&
                f.ArrivalAirport.City.Equals(arrivalCity.Trim(), StringComparison.OrdinalIgnoreCase));
            Array.Sort(found);
            return found;
        }

        public double CalculateTicketPrice(Flight flight, ServiceClass serviceClass, double baggageWeightKg, out double extraBaggageFee)
        {
            if (baggageWeightKg < 0)
                throw new ArgumentException("Вага багажу не може бути від'ємною.");
            if (baggageWeightKg > MaxBaggageWeightKg)
                throw new InvalidOperationException($"Вага багажу ({baggageWeightKg:F1} кг) перевищує максимально допустиму норму ({MaxBaggageWeightKg:F1} кг).");

            double multiplier = serviceClass switch
            {
                ServiceClass.Economy => 1.0,
                ServiceClass.Comfort => 1.35,
                ServiceClass.Business => 2.2,
                _ => 1.0
            };

            double freeAllowance = serviceClass switch
            {
                ServiceClass.Economy => 20.0,
                ServiceClass.Comfort => 25.0,
                ServiceClass.Business => 32.0,
                _ => 20.0
            };

            double extraKg = Math.Max(0, baggageWeightKg - freeAllowance);
            extraBaggageFee = extraKg * ExtraBaggageRate;
            return Math.Round(flight.BasePrice * multiplier + extraBaggageFee, 2);
        }

        public Ticket BuyTicket(string flightNumber, string fullName, string passportNumber, string phoneNumber, ServiceClass serviceClass, double baggageWeightKg)
        {
            Flight? targetFlight = Array.Find(_flights, f => f.FlightNumber.Equals(flightNumber.Trim(), StringComparison.OrdinalIgnoreCase));
            if (targetFlight == null)
                throw new KeyNotFoundException($"Рейс із номером {flightNumber} не знайдено.");

            if (targetFlight.GetAvailableSeats() <= 0)
                throw new InvalidOperationException($"На рейсі {targetFlight.FlightNumber} немає вільних місць.");

            double totalPrice = CalculateTicketPrice(targetFlight, serviceClass, baggageWeightKg, out double extraFee);
            Passenger passenger = new Passenger(_nextPassengerId++, fullName, passportNumber, phoneNumber);

            targetFlight.BookSeat();
            Ticket ticket = new Ticket(_nextTicketId++, targetFlight, passenger, serviceClass, baggageWeightKg, extraFee, totalPrice);

            Array.Resize(ref _tickets, _tickets.Length + 1);
            _tickets[_tickets.Length - 1] = ticket;
            return ticket;
        }

        public Ticket[] GetAllTickets()
        {
            return (Ticket[])_tickets.Clone();
        }

        public double CalculateRevenueByFlight(string flightNumber)
        {
            double sum = 0;
            foreach (Ticket t in _tickets)
            {
                if (t.Flight.FlightNumber.Equals(flightNumber.Trim(), StringComparison.OrdinalIgnoreCase))
                    sum += t.TotalPrice;
            }
            return sum;
        }

        public void CancelTicket(int ticketId)
        {
            int index = Array.FindIndex(_tickets, t => t.Id == ticketId);
            if (index == -1)
                throw new KeyNotFoundException($"Квиток із номером {ticketId} не знайдено.");

            _tickets[index].Flight.ReleaseSeat();

            for (int i = index; i < _tickets.Length - 1; i++)
            {
                _tickets[i] = _tickets[i + 1];
            }
            Array.Resize(ref _tickets, _tickets.Length - 1);
        }
    }
}