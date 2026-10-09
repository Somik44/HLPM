using _1_Array;
using System;

class Program
{
    static void Main(string[] args)
    {
        int[] arr1 = null;
        int[] arr2 = null;
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n\n================ ГЛАВНОЕ МЕНЮ ================");
            Console.WriteLine("1. Задача 'Морской бой' (Battleship)");
            Console.WriteLine("2. Задача 'Перестановка половин массива' (RemoveArray)");
            Console.WriteLine("3. Работа с массивами (MyArray)");
            Console.WriteLine("4. Задача 'Массив с повторами' (ArrayWithRepeats)"); // НОВЫЙ ПУНКТ
            Console.WriteLine("0. Выход");
            Console.Write("Выберите пункт: ");

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Ошибка: введите число.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    Console.WriteLine("\n--- Генерация карты Морского боя ---");
                    Battleship battleship = new Battleship();
                    battleship.SetMap();
                    break;

                case 2:
                    Console.WriteLine("\n--- Перестановка половин массива ---");
                    Console.Write("Введите размер массива N: ");
                    if (int.TryParse(Console.ReadLine(), out int N) && N > 0)
                    {
                        RemoveArray.Reverse(N);
                    }
                    else
                    {
                        Console.WriteLine("Некорректный размер массива.");
                    }
                    break;

                case 3:
                    ShowMyArrayMenu(ref arr1, ref arr2);
                    break;

                case 4:
                    ArrayWithRepeats arrayTask = new ArrayWithRepeats();
                    arrayTask.InitArray();
                    break;

                case 0:
                    running = false;
                    Console.WriteLine("Выход из программы...");
                    break;

                default:
                    Console.WriteLine("Неверный пункт меню. Попробуйте снова.");
                    break;
            }
        }
    }

    static void ShowMyArrayMenu(ref int[] arr1, ref int[] arr2)
    {
        bool subRunning = true;
        while (subRunning)
        {
            Console.WriteLine("\n\n------------- МЕНЮ РАБОТЫ С МАССИВАМИ -------------");
            Console.WriteLine("1. Создать случайный Массив 1");
            Console.WriteLine("2. Создать случайный Массив 2");
            Console.WriteLine("3. Вывести оба массива");
            Console.WriteLine("4. Сложить Массив 1 и Массив 2 (arr1 += arr2)");
            Console.WriteLine("5. Умножить Массив 1 на число");
            Console.WriteLine("6. Найти одинаковые элементы в массивах");
            Console.WriteLine("7. Отсортировать Массив 1 по убыванию");
            Console.WriteLine("8. Статистика Массива 1 (Среднее, Мин, Макс)");
            Console.WriteLine("0. Назад в главное меню");
            Console.Write("Выберите действие: ");

            if (!int.TryParse(Console.ReadLine(), out int choice)) continue;

            Console.WriteLine();
            switch (choice)
            {
                case 1:
                    Console.Write("Введите размер Массива 1: ");
                    if (int.TryParse(Console.ReadLine(), out int n1) && n1 > 0) arr1 = MyArray.InitArray(n1);
                    else Console.WriteLine("Некорректный размер.");
                    break;
                case 2:
                    Console.Write("Введите размер Массива 2: ");
                    if (int.TryParse(Console.ReadLine(), out int n2) && n2 > 0) arr2 = MyArray.InitArray(n2);
                    else Console.WriteLine("Некорректный размер.");
                    break;
                case 3:
                    if (arr1 != null) { Console.Write("Массив 1: "); MyArray.PrintArray(arr1); } else Console.WriteLine("Массив 1 не создан.");
                    if (arr2 != null) { Console.Write("Массив 2: "); MyArray.PrintArray(arr2); } else Console.WriteLine("Массив 2 не создан.");
                    break;
                case 4:
                    if (arr1 == null || arr2 == null) { Console.WriteLine("Сначала создайте оба массива!"); break; }
                    if (MyArray.SumArrays(arr1, arr2)) { Console.WriteLine("Массивы успешно сложены:"); MyArray.PrintArray(arr1); }
                    else Console.WriteLine("Ошибка: массивы имеют разную длину!");
                    break;
                case 5:
                    if (arr1 == null) { Console.WriteLine("Сначала создайте Массив 1!"); break; }
                    Console.Write("Введите множитель: ");
                    if (int.TryParse(Console.ReadLine(), out int mult)) { MyArray.MultArr(arr1, mult); MyArray.PrintArray(arr1); }
                    break;
                case 6:
                    if (arr1 == null || arr2 == null) { Console.WriteLine("Сначала создайте оба массива!"); break; }
                    Console.Write("Одинаковые элементы: "); MyArray.IdentElements(arr1, arr2); Console.WriteLine();
                    break;
                case 7:
                    if (arr1 == null) { Console.WriteLine("Сначала создайте Массив 1!"); break; }
                    MyArray.SortByDesc(arr1); MyArray.PrintArray(arr1);
                    break;
                case 8:
                    if (arr1 == null) { Console.WriteLine("Сначала создайте Массив 1!"); break; }
                    MyArray.AverageValue(arr1); MyArray.MinValue(arr1); MyArray.MaxValue(arr1);
                    break;
                case 0: subRunning = false; break;
                default: Console.WriteLine("Неверный пункт меню."); break;
            }
        }
    }
}