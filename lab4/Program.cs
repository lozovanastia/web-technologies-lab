using System;
using System.Globalization;

class Lab4Variant7
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Введіть вихідні дані для розрахунку:");
        double xNach = ReadDouble("x_nach = ", -5);
        double xKon  = ReadDouble("x_kon  = ", 5);
        double dx    = ReadDouble("dx     = ", 1);
        if (dx <= 0)
        {
            Console.WriteLine("Помилка: крок dx має бути більшим за 0.");
            return;
        }
        Console.WriteLine("\nТаблиця значень функції:");
        Console.WriteLine("-----------------------------------------");
        Console.WriteLine($"{"x",10} | {"y",15} | {"Гілка"}");
        Console.WriteLine("-----------------------------------------");
        double sumY = 0;
        int countN = 0;
        int steps = (int)Math.Floor((xKon - xNach) / dx + 1e-9);
        for (int i = 0; i <= steps; i++)
        {
            double x = xNach + i * dx;
            double y;
            string branch;
            if (x > 0)
            {
                y = Math.Sqrt(x);
                branch = "x > 0 (sqrt)";
            }
            else
            {
                y = x * x;
                branch = "x <= 0 (x^2)";
            }
            sumY += y;
            countN++;
            Console.WriteLine($"{x,10:F2} | {y,15:F4} | {branch}");
        }
        Console.WriteLine("-----------------------------------------");
        Console.WriteLine($"Кількість точок (N): {countN}");
        Console.WriteLine($"Сума значень (S):   {sumY:F4}");
    }

    static double ReadDouble(string prompt, double defaultValue)
    {
        Console.Write(prompt);
        string input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
            return defaultValue;
        input = input.Trim().Replace(',', '.');
        return double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double value)
            ? value
            : defaultValue;
    }
}
