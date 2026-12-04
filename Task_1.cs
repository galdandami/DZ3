using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Задача 1");
        Console.WriteLine("Проверка, упорядочена ли последовательность из 10 чисел по возрастанию");
        int[] numbers = new int[10];
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write($"Введите число {i + 1}: ");
            numbers[i] = int.Parse(Console.ReadLine());
        }

        int violation = -1;
        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] <= numbers[i - 1])
            {
                violation = i + 1;
                break;
            }
        }

        if (violation == -1)
        {
            Console.WriteLine("Последовательность упорядочена по возрастанию.");
        }
        else
        {
            Console.WriteLine($"Последовательность не упорядочена. Первое нарушение — число номер {violation}.");
        }
    }
}
