using System;
using System.Globalization;

namespace Lab2_Variant7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Обчислення виразів z1 та z2 для Варіанта 7");
            Console.WriteLine("Введіть кут alpha (наприклад: 0, 1.57, pi, pi/2, 2*pi): ");

            string rawInput = Console.ReadLine() ?? "0";
            if (!TryParseAngle(rawInput, out double alpha))
            {
                Console.WriteLine("Помилка введення! Використано значення alpha = 0.");
                alpha = 0;
            }

            // Формула 1: z1 = (cos(3*pi/8 - alpha/4))^2 - (cos(11*pi/8 + alpha/4))^2
            double term1 = Math.Cos((3.0 / 8.0) * Math.PI - alpha / 4.0);
            double term2 = Math.Cos((11.0 / 8.0) * Math.PI + alpha / 4.0);
            double z1 = Math.Pow(term1, 2) - Math.Pow(term2, 2);

            // Формула 2: z2 = (sqrt(2) / 2) * sin(alpha / 2)
            double z2 = (Math.Sqrt(2.0) / 2.0) * Math.Sin(alpha / 2.0);

            Console.WriteLine($"\nalpha = {alpha:F10} рад");
            Console.WriteLine($"z1 = {z1:F10}");
            Console.WriteLine($"z2 = {z2:F10}");
            Console.WriteLine($"Різниця |z1 - z2| = {Math.Abs(z1 - z2):E3}");

            Console.WriteLine("\nДля завершення програми натисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static bool TryParseAngle(string input, out double angle)
        {
            angle = 0;
            string s = input.Trim().ToLower().Replace(',', '.').Replace(" ", "");
            if (string.IsNullOrEmpty(s))
                return false;

            int sign = 1;
            if (s.StartsWith("-"))
            {
                sign = -1;
                s = s.Substring(1);
            }
            else if (s.StartsWith("+"))
            {
                s = s.Substring(1);
            }

            // Підтримка виразів виду: pi, pi/2, 3*pi/4, 2*pi
            if (s.Contains("pi"))
            {
                string[] parts = s.Split('/');
                if (parts.Length > 2)
                    return false;

                if (!TryEvalPiPart(parts[0], out double numerator))
                    return false;

                double denominator = 1.0;
                if (parts.Length == 2)
                {
                    if (!double.TryParse(parts[1], NumberStyles.Any, CultureInfo.InvariantCulture, out denominator) || denominator == 0)
                        return false;
                }

                angle = sign * (numerator / denominator);
                return true;
            }

            if (double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out double val))
            {
                angle = sign * val;
                return true;
            }

            return false;
        }

        static bool TryEvalPiPart(string part, out double value)
        {
            value = 0;
            if (part == "pi")
            {
                value = Math.PI;
                return true;
            }

            if (part.EndsWith("*pi"))
            {
                string coeffStr = part.Substring(0, part.Length - 3);
                if (double.TryParse(coeffStr, NumberStyles.Any, CultureInfo.InvariantCulture, out double coeff))
                {
                    value = coeff * Math.PI;
                    return true;
                }
            }

            return false;
        }
    }
}
