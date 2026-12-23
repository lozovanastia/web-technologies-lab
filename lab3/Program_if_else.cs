// Лабораторна робота №3. Програмування обчислювальних процесів, що розгалужуються.
// Варіант 7. Повний оператор if / else.
using System;
using System.Globalization;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Лабораторна робота №3 | Варіант 7 (if / else)");
        Console.WriteLine("Студент: [Лозова Анастасія], Група: [6.04.G20.010.25.1]");

        if (!ReadDouble("a = ", out double a)) return;
        if (!ReadDouble("b = ", out double b)) return;
        if (!ReadDouble("c = ", out double c)) return;
        if (!ReadDouble("x = ", out double x)) return;

        string branchName;
        string selectedResult;

        if (c < 0 && x != 0)
        {
            branchName = "Гілка 1 (c < 0 і x != 0)";
            selectedResult = Format(-a * x - c);
        }
        else if (c > 0 && x == 0)
        {
            branchName = "Гілка 2 (c > 0 і x == 0)";
            selectedResult = Math.Abs(c) < 1e-12 ? "не визначено (ділення на 0)" : Format((x - a) / (-c));
        }
        else
        {
            branchName = "Гілка 3 (в інших випадках)";
            double denom = c - a;
            selectedResult = Math.Abs(denom) < 1e-12 ? "не визначено (ділення на 0)" : Format((b * x) / denom);
        }

        Console.WriteLine($"\nF = {selectedResult}  [{branchName}]");
    }

    static bool ReadDouble(string prompt, out double value)
    {
        Console.Write(prompt);
        string normalized = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
        if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
            return true;

        Console.WriteLine("Помилка вводу: введіть дійсне число.");
        return false;
    }

    static string Format(double v) => v.ToString("G6", CultureInfo.InvariantCulture);
}
