using System;

namespace Lab_4
{
    public class Program
    {
        public static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== МЕНЮ =====");
                Console.WriteLine("1. Светофор");
                Console.WriteLine("2. Менеджер задач");
                Console.WriteLine("3. Банковский счёт");
                Console.WriteLine("4. Учёт рабочего времени сотрудников");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите задание: ");

                string? choice = Console.ReadLine();

                if (choice == "0")
                {
                    Console.WriteLine("Выход из программы.");
                    break;
                }

                Console.Clear();

                switch (choice)
                {
                    case "1":
                        Task_1.Start();
                        break;
                    case "2":
                        Task_2.Start();
                        break;
                    case "3":
                        Task_3.Start();
                        break;
                    case "4":
                        Task_4.Start();
                        break;
                    default:
                        Console.WriteLine("Такого пункта меню нет.");
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Нажмите любую клавишу, чтобы вернуться в меню...");
                Console.ReadKey(intercept: true);
            }
        }
    }
}
