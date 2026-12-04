using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Задача 5");
        Console.WriteLine("Подсчёт кукол Hello Kitty и Barbie doll в сумке");
        string[] items = { "Hello Kitty", "Robot", "Barbie doll", "Book", "Hello Kitty", "Barbie doll", "Car", "Barbie doll" };

        int count = 0;
        foreach (string item in items)
        {
            if (item == "Hello Kitty" || item == "Barbie doll")
            {
                count++;
            }
        }

        Console.WriteLine($"В сумке {count} кукол.");
    }
}
