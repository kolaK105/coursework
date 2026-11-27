using System;
using System.Text;
using AirlineTicketingBasic.Models;
using AirlineTicketingBasic.Services;

namespace AirlineTicketingBasic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            AirlineManager manager = new AirlineManager();
            SeedInitialFlights(manager);

            while (true)
            {
                Console.WriteLine("\n================ АВІАКОМПАНІЯ ТА ПРОДАЖ КВИТКІВ ================");
                Console.WriteLine("1. Показати розклад усіх рейсів");
                Console.WriteLine("2. Додати новий авіарейс");
                Console.WriteLine("3. Пошук рейсів за напрямком");
                Console.WriteLine("4. Купити авіаквиток");
                Console.WriteLine("5. Переглянути оформлені квитки та виручку за рейсом");
                Console.WriteLine("6. Скасувати оформлений квиток");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");

                string choice = (Console.ReadLine() ?? "").Trim();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            int sortOption = InputValidator.ReadInt("Сортування (1 - за датою вильоту, 2 - за ціною): ", 1, 2);
                            Flight[] flights = manager.GetAllFlights(sortOption == 2);
                            if (flights.Length == 0)
                                Console.WriteLine("Розклад рейсів порожній.");
                            else
                                foreach (Flight f in flights) Console.WriteLine(f);
                            break;

                        case "2":
                            string fNum = InputValidator.ReadString("Номер рейсу (наприклад, PS-405): ");
                            string depCode = InputValidator.ReadIataCode("Код аеропорту вильоту (3 літери): ");
                            string depCity = InputValidator.ReadString("Місто вильоту: ");
                            string depName = InputValidator.ReadString("Назва аеропорту вильоту: ");
                            string arrCode = InputValidator.ReadIataCode("Код аеропорту прибуття (3 літери): ");
                            string arrCity = InputValidator.ReadString("Місто прибуття: ");
                            string arrName = InputValidator.ReadString("Назва аеропорту прибуття: ");
                            DateTime depTime = InputValidator.ReadDateTime("Дата та час вильоту (дд.мм.рррр гг:хх): ");
                            int seats = InputValidator.ReadInt("Кількість місць (1..850): ", 1, 850);
                            double price = InputValidator.ReadDouble("Базова ціна квитка (грн): ", 100, 200000);

                            Airport dep = new Airport(10, depCode, depName, depCity, "Україна");
                            Airport arr = new Airport(20, arrCode, arrName, arrCity, "ЄС");
                            manager.AddFlight(fNum, dep, arr, depTime, seats, price);
                            Console.WriteLine("Рейс успішно додано до розкладу.");
                            break;

                        case "3":
                            string from = InputValidator.ReadString("Місто вильоту: ");
                            string to = InputValidator.ReadString("Місто призначення: ");
                            Flight[] found = manager.SearchFlights(from, to);
                            if (found.Length == 0)
                                Console.WriteLine("Рейсів за цим напрямком не знайдено.");
                            else
                                foreach (Flight f in found) Console.WriteLine(f);
                            break;

                        case "4":
                            string flightNo = InputValidator.ReadString("Номер рейсу: ");
                            string name = InputValidator.ReadString("ПІБ пасажира: ");
                            string passport = InputValidator.ReadString("Серія та номер паспорта: ");
                            string phone = InputValidator.ReadString("Контактний телефон: ");
                            int cls = InputValidator.ReadInt("Клас обслуговування (1 - Economy, 2 - Comfort, 3 - Business): ", 1, 3);
                            double weight = InputValidator.ReadDouble("Вага багажу (кг): ", 0, 100);

                            Ticket ticket = manager.BuyTicket(flightNo, name, passport, phone, (ServiceClass)cls, weight);
                            Console.WriteLine("Квиток успішно оформлено:");
                            Console.WriteLine(ticket);
                            break;

                        case "5":
                            Ticket[] tickets = manager.GetAllTickets();
                            if (tickets.Length == 0)
                                Console.WriteLine("Оформлених квитків поки що немає.");
                            else
                            {
                                foreach (Ticket t in tickets) Console.WriteLine(t);
                                string revFlight = InputValidator.ReadString("Введіть номер рейсу для підрахунку виручки: ");
                                double revenue = manager.CalculateRevenueByFlight(revFlight);
                                Console.WriteLine($"Загальна виручка за рейсом {revFlight.ToUpperInvariant()}: {revenue:F2} грн");
                            }
                            break;

                        case "6":
                            int ticketId = InputValidator.ReadInt("Введіть номер квитка для скасування: ", 1, 100000);
                            manager.CancelTicket(ticketId);
                            Console.WriteLine("Квиток скасовано, місце на рейсі звільнено.");
                            break;

                        case "0":
                            Console.WriteLine("Роботу програми завершено.");
                            return;

                        default:
                            Console.WriteLine("Невідомий пункт меню.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Помилка виконання операції: {ex.Message}");
                }
            }
        }

        private static void SeedInitialFlights(AirlineManager manager)
        {
            Airport kbp = new Airport(1, "KBP", "Бориспіль", "Київ", "Україна");
            Airport lwo = new Airport(2, "LWO", "Львів ім. Данила Галицького", "Львів", "Україна");
            Airport waw = new Airport(3, "WAW", "Аеропорт ім. Фридерика Шопена", "Варшава", "Польща");
            Airport lhr = new Airport(4, "LHR", "Хітроу", "Лондон", "Велика Британія");
            Airport vie = new Airport(5, "VIE", "Швехат", "Відень", "Австрія");

            manager.AddFlight("PS-101", kbp, waw, new DateTime(2026, 12, 20, 10, 30, 0), 120, 3200);
            manager.AddFlight("PS-204", lwo, lhr, new DateTime(2026, 12, 21, 14, 15, 0), 2, 4800);
            manager.AddFlight("PS-315", kbp, vie, new DateTime(2026, 12, 22, 08, 45, 0), 90, 3900);
        }
    }
}
