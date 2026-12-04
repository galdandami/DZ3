using System;

class Program
{
    static string GetDrink(string profession)
    {
        switch (profession.Trim().ToLower())
        {
            case "jabroni":
                return "Patron Tequila";
            case "school counselor":
                return "Anything with Alcohol";
            case "programmer":
                return "Hipster Craft Beer";
            case "bike gang member":
                return "Moonshine";
            case "politician":
                return "Your tax dollars";
            case "rapper":
                return "Cristal";
            default:
                return "Beer";
        }
    }

    static void Main()
    {
        Console.WriteLine("Задача 3");
        Console.WriteLine("Определение напитка по профессии");
        Console.Write("Введите профессию: ");
        string profession = Console.ReadLine();
        Console.WriteLine(GetDrink(profession));
    }
}
