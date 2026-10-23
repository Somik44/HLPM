using System;

namespace Lab_2
{
    internal class Validator
    {
        static public void IsValid(string text)
        {
            Stack stack = new Stack();

            for (int i = 0; i < text.Length; i++)
            {
                char v = text[i];

                if (v == '(')
                {
                    stack.Push(1);
                }
                else if (v == ')')
                {
                    if (stack.Size() == 0)
                    {
                        Console.WriteLine($"Нет. Лишняя правая (закрывающая) скобка на позиции {i + 1}");
                        return;
                    }
                    else
                    {
                        stack.Pop();
                    }
                }
            }

            if (stack.Size() != 0)
            {
                Console.WriteLine($"Нет. Лишних левых (открывающих) скобок: {stack.Size()}");
            }
            else
            {
                Console.WriteLine("Да");
            }
        }
    }
}