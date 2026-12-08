namespace Lab_3;

class Lab3
{
    public static void Run()
    {
        Console.WriteLine("Одномерный массив целых чисел");
        Console.WriteLine();

        int size = Program.ReadInt("Размер массива (1–10000): ", 1, 10000);
        var values = new IntArray(size);
        bool finished = false;

        while (!finished)
        {
            Console.WriteLine();
            Console.WriteLine("1. Ввести элементы вручную");
            Console.WriteLine("2. Заполнить случайными числами");
            Console.WriteLine("3. Напечатать диапазон элементов");
            Console.WriteLine("4. Найти индексы значения");
            Console.WriteLine("5. Удалить все вхождения значения");
            Console.WriteLine("6. Найти максимум");
            Console.WriteLine("7. Сложить с другим массивом такой же длины");
            Console.WriteLine("8. Отсортировать по возрастанию");
            Console.WriteLine("9. Создать массив другого размера");
            Console.WriteLine("0. Вернуться в главное меню");

            int choice = Program.ReadInt("Действие: ", 0, 9);
            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    values.InputData();
                    break;
                case 2:
                    int minimum = Program.ReadInt("Минимум случайного значения: ", -1000000, 1000000);
                    int maximum = Program.ReadInt("Максимум случайного значения: ", minimum, 1000000);
                    values.InputDataRandom(minimum, maximum);
                    values.Print(0, values.Length - 1);
                    break;
                case 3:
                    if (values.Length == 0)
                    {
                        values.Print(0, -1);
                    }
                    else
                    {
                        int startIndex = Program.ReadInt("Начальный индекс: ", 0, values.Length - 1);
                        int endIndex = Program.ReadInt("Конечный индекс: ", 0, values.Length - 1);
                        values.Print(startIndex, endIndex);
                    }

                    break;
                case 4:
                    int searchedValue = Program.ReadInt("Искомое значение: ", int.MinValue, int.MaxValue);
                    values.FindValue(in searchedValue, out List<int> indexes);
                    Console.WriteLine(indexes.Count == 0
                        ? "Значение не найдено."
                        : $"Индексы: {string.Join(", ", indexes)}");
                    break;
                case 5:
                    int valueToDelete = Program.ReadInt("Удаляемое значение: ", int.MinValue, int.MaxValue);
                    int removed = 0;
                    values.DelValue(in valueToDelete, ref removed);
                    Console.WriteLine($"Удалено элементов: {removed}.");
                    break;
                case 6:
                    Console.WriteLine(values.Length == 0
                        ? "В пустом массиве нет максимального элемента."
                        : $"Максимум: {values.FindMax()}");
                    break;
                case 7:
                    var second = new IntArray(values.Length);
                    Console.WriteLine("Введите элементы второго массива:");
                    second.InputData();

                    if (values.Add(in second, out IntArray sum))
                    {
                        Console.WriteLine("Сумма массивов:");
                        sum.Print(0, sum.Length - 1);
                    }
                    else
                    {
                        Console.WriteLine("Длины массивов должны совпадать.");
                    }

                    break;
                case 8:
                    values.Sort();
                    values.Print(0, values.Length - 1);
                    break;
                case 9:
                    size = Program.ReadInt("Новый размер массива (1–10000): ", 1, 10000);
                    values = new IntArray(size);
                    Console.WriteLine("Создан новый массив. Заполните его вручную или случайными числами.");
                    break;
                case 0:
                    finished = true;
                    break;
            }
        }
    }
}

class IntArray
{
    private int[] _items;

    public IntArray(int size)
    {
        if (size < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(size));
        }

        _items = new int[size];
    }

    public int Length => _items.Length;

    public void InputData()
    {
        for (int i = 0; i < _items.Length; i++)
        {
            _items[i] = Program.ReadInt($"Элемент [{i}]: ", int.MinValue, int.MaxValue);
        }
    }

    public void InputDataRandom(int minimum, int maximum)
    {
        for (int i = 0; i < _items.Length; i++)
        {
            _items[i] = Random.Shared.Next(minimum, maximum + 1);
        }
    }

    public void Print(int startIndex, int endIndex)
    {
        if (_items.Length == 0)
        {
            Console.WriteLine("Массив пуст.");
            return;
        }

        if (startIndex < 0 || endIndex >= _items.Length || startIndex > endIndex)
        {
            Console.WriteLine($"Укажите диапазон индексов от 0 до {_items.Length - 1}.");
            return;
        }

        for (int i = startIndex; i <= endIndex; i++)
        {
            Console.WriteLine($"[{i}] = {_items[i]}");
        }
    }

    public void FindValue(in int value, out List<int> indexes)
    {
        indexes = new List<int>();

        for (int i = 0; i < _items.Length; i++)
        {
            if (_items[i] == value)
            {
                indexes.Add(i);
            }
        }
    }

    public void DelValue(in int value, ref int removedCount)
    {
        removedCount = 0;
        int writeIndex = 0;

        for (int readIndex = 0; readIndex < _items.Length; readIndex++)
        {
            if (_items[readIndex] == value)
            {
                removedCount++;
            }
            else
            {
                _items[writeIndex] = _items[readIndex];
                writeIndex++;
            }
        }

        var shortened = new int[writeIndex];

        for (int i = 0; i < writeIndex; i++)
        {
            shortened[i] = _items[i];
        }

        _items = shortened;
    }

    public int FindMax()
    {
        int maximum = _items[0];

        for (int i = 1; i < _items.Length; i++)
        {
            if (_items[i] > maximum)
            {
                maximum = _items[i];
            }
        }

        return maximum;
    }

    public bool Add(in IntArray other, out IntArray result)
    {
        if (_items.Length != other._items.Length)
        {
            result = null;
            return false;
        }

        result = new IntArray(_items.Length);

        for (int i = 0; i < _items.Length; i++)
        {
            result._items[i] = _items[i] + other._items[i];
        }

        return true;
    }

    public void Sort()
    {
        for (int i = 1; i < _items.Length; i++)
        {
            int current = _items[i];
            int position = i - 1;

            while (position >= 0 && _items[position] > current)
            {
                _items[position + 1] = _items[position];
                position--;
            }

            _items[position + 1] = current;
        }
    }
}
