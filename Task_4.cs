using System;

class Program
{
    enum Weekday
    {
        Понедельник = 1,
        Вторник,
        Среда,
        Четверг,
        Пятница,
        Суббота,
        Воскресенье
    }

    static void Main()
    {
        Console.WriteLine("Задача 4");
        Console.WriteLine("Название дня недели по его номеру");
        Console.Write("Введите номер дня недели (от 1 до 7): ");
        int number = int.Parse(Console.ReadLine());

        if (number >= 1 && number <= 7)
        {
            Weekday day = (Weekday)number;
            Console.WriteLine(day.ToString().ToLower());
        }
        else
        {
            Console.WriteLine("Ошибка: номер дня недели должен быть от 1 до 7.");
        }
    }
}
