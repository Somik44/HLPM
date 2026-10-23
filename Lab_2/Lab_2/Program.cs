using System;

namespace Lab_2
{
    class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("ГЛАВНОЕ МЕНЮ");
                Console.WriteLine("1 - Задача 1: Стек");
                Console.WriteLine("2 - Задача 2: Очередь");
                Console.WriteLine("3 - Задача 3: Проверка расстановки скобок");
                Console.WriteLine("4 - Задача 4: Дек (двусторонняя очередь)");
                Console.WriteLine("0 - Выход из программы");
                Console.Write("\nВыберите задачу: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RunStackTask();
                        break;
                    case "2":
                        RunQueueTask();
                        break;
                    case "3":
                        RunValidatorTask();
                        break;
                    case "4":
                        RunDequeTask();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный ввод. Нажмите Enter...");
                        Console.ReadLine();
                        break;
                }
            }
        }

        static void RunStackTask()
        {
            Console.Clear();
            Console.WriteLine("--- Задача 1: Стек (для выхода в меню введите 'exit') ---");
            Stack stack = new Stack();

            while (true)
            {
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) continue;

                string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string command = parts[0].ToLower();

                switch (command)
                {
                    case "push":
                        int value = int.Parse(parts[1]);
                        stack.Push(value);
                        Console.WriteLine("ok");
                        break;
                    case "pop":
                        Console.WriteLine(stack.Pop());
                        break;
                    case "back":
                        Console.WriteLine(stack.Back());
                        break;
                    case "size":
                        Console.WriteLine(stack.Size());
                        break;
                    case "clear":
                        stack.Clear();
                        Console.WriteLine("ok");
                        break;
                    case "exit":
                        Console.WriteLine("bye");
                        return;
                    default:
                        Console.WriteLine("Неизвестная команда");
                        break;
                }
            }
        }

        static void RunQueueTask()
        {
            Console.Clear();
            Console.WriteLine("--- Задача 2: Очередь (для выхода в меню введите 'exit') ---");
            Queue queue = new Queue();

            while (true)
            {
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) continue;

                string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string command = parts[0].ToLower();

                switch (command)
                {
                    case "push":
                        int value = int.Parse(parts[1]);
                        queue.Push(value);
                        Console.WriteLine("ok");
                        break;
                    case "pop":
                        if (queue.Size() == 0) Console.WriteLine("error");
                        else Console.WriteLine(queue.Pop());
                        break;
                    case "front":
                        if (queue.Size() == 0) Console.WriteLine("error");
                        else Console.WriteLine(queue.Front());
                        break;
                    case "size":
                        Console.WriteLine(queue.Size());
                        break;
                    case "clear":
                        queue.Clear();
                        Console.WriteLine("ok");
                        break;
                    case "exit":
                        Console.WriteLine("bye");
                        return;
                    default:
                        Console.WriteLine("Неизвестная команда");
                        break;
                }
            }
        }

        static void RunValidatorTask()
        {
            Console.Clear();
            Console.WriteLine("--- Задача 3: Проверка скобок ---");
            Console.WriteLine("Введите текст для проверки (например: (a + b) * (c - d)):");

            string text = Console.ReadLine();

            if (!string.IsNullOrEmpty(text))
            {
                Validator.IsValid(text);
            }

            Console.WriteLine("\nНажмите Enter, чтобы вернуться в главное меню...");
            Console.ReadLine();
        }

        static void RunDequeTask()
        {
            Console.Clear();
            Console.WriteLine("--- Задача 4: Дек (для выхода в меню введите 'exit') ---");
            Console.WriteLine("Доступные команды:");
            Console.WriteLine("push_front n, push_back n, pop_front, pop_back, remove n, find n, print");

            Deque<int> deque = new Deque<int>();

            while (true)
            {
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) continue;

                string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string command = parts[0].ToLower();

                switch (command)
                {
                    case "push_front":
                        deque.AddFirst(int.Parse(parts[1]));
                        Console.WriteLine("ok");
                        break;
                    case "push_back":
                        deque.AddLast(int.Parse(parts[1]));
                        Console.WriteLine("ok");
                        break;
                    case "pop_front":
                        deque.RemoveFirst();
                        Console.WriteLine("ok");
                        break;
                    case "pop_back":
                        deque.RemoveLast();
                        Console.WriteLine("ok");
                        break;
                    case "remove":
                        deque.RemoveByValue(int.Parse(parts[1]));
                        break;
                    case "find":
                        var positions = deque.NumberInQueue(int.Parse(parts[1]));
                        if (positions.Count == 0)
                            Console.WriteLine("Not Found");
                        else
                            Console.WriteLine(string.Join(", ", positions));
                        break;
                    case "print":
                        deque.PrintQueue();
                        Console.WriteLine();
                        break;
                    case "exit":
                        Console.WriteLine("bye");
                        return;
                    default:
                        Console.WriteLine("Неизвестная команда");
                        break;
                }
            }
        }
    }
}