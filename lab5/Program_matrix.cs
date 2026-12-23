using System;
using System.Globalization;

// Лабораторна робота №5, варіант 7, завдання 2.
// Сформувати матрицю F з 3 рядків та 4 стовпців, знайти кількість додатних елементів.
class Lab5Task2Variant7
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        const int rows = 3, cols = 4;
        double[,] F = new double[rows, cols];

        Console.WriteLine("Введіть елементи матриці F (3 x 4):");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"F[{i},{j}] = ");
                string s = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
                if (!double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out F[i, j]))
                {
                    Console.WriteLine("Помилка вводу: введіть число.");
                    return;
                }
            }
        }

        int count = 0;
        Console.WriteLine("\nМатриця F:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{F[i, j],8}");
                if (F[i, j] > 0)
                    count++;
            }
            Console.WriteLine();
        }

        Console.WriteLine($"\nКількість додатних елементів: {count}");
    }
}
