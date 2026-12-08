using System;
using System.Threading;

namespace Lab_4
{
    public class Task_1
    {
        public static void Start()
        {
            Console.WriteLine("Нажмите Esc, чтобы остановить светофор и вернуться в меню.");
            Thread.Sleep(1200);

            while (true)
            {
                if (!RunLight("Красный", 20))
                    return;

                if (!RunLight("Желтый", 5))
                    return;

                if (!RunLight("Зеленый", 15))
                    return;
            }
        }

        private static bool RunLight(string color, int seconds)
        {
            Console.WriteLine(color);

            for (int i = seconds; i > 0; i--)
            {
                Console.WriteLine(i);
                Thread.Sleep(1000);

                if (Console.KeyAvailable && Console.ReadKey(intercept: true).Key == ConsoleKey.Escape)
                {
                    Console.Clear();
                    return false;
                }
            }

            Console.Clear();
            return true;
        }
    }
}
