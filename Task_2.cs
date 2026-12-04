using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Задача 2");
        Console.WriteLine("Определение достоинства карты по её номеру");
        Console.Write("Введите номер карты (от 6 до 14): ");

        try
        {
            int k = int.Parse(Console.ReadLine());

            switch (k)
            {
                case 6:
                    Console.WriteLine("шестерка");
                    break;
                case 7:
                    Console.WriteLine("семерка");
                    break;
                case 8:
                    Console.WriteLine("восьмерка");
                    break;
                case 9:
                    Console.WriteLine("девятка");
                    break;
                case 10:
                    Console.WriteLine("десятка");
                    break;
                case 11:
                    Console.WriteLine("валет");
                    break;
                case 12:
                    Console.WriteLine("дама");
                    break;
                case 13:
                    Console.WriteLine("король");
                    break;
                case 14:
                    Console.WriteLine("туз");
                    break;
                default:
                    throw new Exception("Ошибка: номер карты должен быть от 6 до 14.");
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка: нужно ввести целое число.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            Console.WriteLine("Программа завершена.");
        }
    }
}
