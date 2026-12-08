using System.Globalization;
using System.Text;

namespace Lab_3;

class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");

        while (true)
        {
            Console.WriteLine("Лабораторная работа: классы и модификаторы параметров");
            Console.WriteLine();
            Console.WriteLine("1. Система обработки заказов интернет-магазина");
            Console.WriteLine("2. Модель работы пиццерии");
            Console.WriteLine("3. Одномерный массив целых чисел");
            Console.WriteLine("0. Выход");

            int choice = Program.ReadInt("Выберите лабораторную работу: ", 0, 3);
            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    Lab1.Run();
                    break;
                case 2:
                    Lab2.Run();
                    break;
                case 3:
                    Lab3.Run();
                    break;
                case 0:
                    return;
            }

            Console.WriteLine();
            Console.Write("Нажмите Enter, чтобы вернуться в главное меню...");
            Console.ReadLine();
            Console.WriteLine();
        }
    }
    public static int ReadInt(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? string.Empty;

            if (int.TryParse(input, out int value) && value >= minimum && value <= maximum)
            {
                return value;
            }

            Console.WriteLine($"Введите целое число от {minimum} до {maximum}.");
        }
    }

    public static decimal ReadDecimal(string prompt, decimal minimum, decimal maximum)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? string.Empty;

            if ((decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal value)
                || decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out value))
                && value >= minimum && value <= maximum)
            {
                return value;
            }

            Console.WriteLine($"Введите число от {minimum} до {maximum}.");
        }
    }

    public static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = (Console.ReadLine() ?? string.Empty).Trim();

            if (value.Length > 0)
            {
                return value;
            }

            Console.WriteLine("Поле не должно быть пустым.");
        }
    }
}
