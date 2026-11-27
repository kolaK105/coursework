using System;
using System.Globalization;
using System.Linq;

namespace AirlineTicketingBasic
{
    public static class InputValidator
    {
        public static string ReadString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();
                Console.WriteLine("Помилка: значення не може бути порожнім.");
            }
        }

        public static string ReadIataCode(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim();
                if (input.Length == 3 && input.All(char.IsLetter))
                    return input.ToUpperInvariant();
                Console.WriteLine("Помилка: код аеропорту має складатися з 3 літер (наприклад, KBP).");
            }
        }

        public static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                    return value;
                Console.WriteLine($"Помилка: введіть ціле число від {min} до {max}.");
            }
        }

        public static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string raw = (Console.ReadLine() ?? "").Replace(',', '.');
                if (double.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out double value) && value >= min && value <= max)
                    return value;
                Console.WriteLine($"Помилка: введіть число від {min} до {max}.");
            }
        }

        public static DateTime ReadDateTime(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string raw = (Console.ReadLine() ?? "").Trim();
                if (DateTime.TryParseExact(raw, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                    return dt;
                Console.WriteLine("Помилка: введіть дату та час у форматі дд.мм.рррр гг:хх (наприклад, 25.12.2026 14:30).");
            }
        }
    }
}
