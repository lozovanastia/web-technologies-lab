using System;

class Lab5Task1Variant7
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        const int n = 11;
        double[] D = new double[n];

        Console.WriteLine($"Введіть {n} елементів вектора D:");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"D[{i}] = ");
            D[i] = Convert.ToDouble(Console.ReadLine());
        }

        Console.WriteLine("\nВихідний вектор D:");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"{D[i]}  ");
        }

        Console.WriteLine("\n\nЕлементи з парними індексами:");
        for (int i = 0; i < n; i += 2)
        {
            Console.WriteLine($"D[{i}] = {D[i]}");
        }
    }
}
