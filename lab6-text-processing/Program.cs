using System;
using System.Text;

// Лабораторна робота №6. Обробка текстових даних. Варіант 7.
// Вивести введену послідовність слів у зворотному порядку.
class Program
{
    // Розбиває рядок на слова (роздільники - пробіли та розділові знаки)
    static string[] SplitWords(string text)
    {
        char[] separators = { ' ', '\t', ',', '.', '!', '?', ';', ':' };
        return text.Split(separators, StringSplitOptions.RemoveEmptyEntries);
    }

    // Збирає слова в один рядок, починаючи з останнього
    static string Reverse(string[] words)
    {
        StringBuilder result = new StringBuilder();
        for (int i = words.Length - 1; i >= 0; i--)
        {
            result.Append(words[i]);
            if (i > 0)
                result.Append(' ');
        }
        return result.ToString();
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        // щоб українські літери коректно зчитувалися з клавіатури
        Console.InputEncoding = Console.IsInputRedirected ? Encoding.UTF8 : Encoding.Unicode;

        Console.WriteLine("Лабораторна робота №6, варіант 7");
        Console.WriteLine("Введіть послідовність слів:");
        string text = Console.ReadLine() ?? "";

        string[] words = SplitWords(text);

        if (words.Length == 0)
        {
            Console.WriteLine("Слів не введено.");
        }
        else
        {
            Console.WriteLine("Кількість слів: " + words.Length);
            Console.WriteLine("Слова у зворотному порядку:");
            Console.WriteLine(Reverse(words));
        }

        if (!Console.IsInputRedirected)
        {
            Console.WriteLine("Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}