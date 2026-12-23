using System;
public class HelloWorld
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        Console.WriteLine("Лозова");

        DateTime currentDateTime = DateTime.Now;
        Console.WriteLine($"Today is {currentDateTime}"); // Дата виконання

        Console.ReadKey();
    }
}
