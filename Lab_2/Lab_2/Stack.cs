using System;

namespace Lab_2
{
    public class Stack
    {
        private int[] Values = new int[100];
        private int Index = -1;

        public void Push(int n)
        {
            if (Index == Values.Length - 1)
                throw new InvalidOperationException("Стек переполнен");

            Index++;
            Values[Index] = n;
        }

        public int Pop()
        {
            if (Index == -1)
                throw new InvalidOperationException("Стек пуст");

            int value = Values[Index];
            Index--;
            return value;
        }

        public int Back()
        {
            if (Index == -1)
                throw new InvalidOperationException("Стек пуст");

            return Values[Index];
        }

        public int Size() => Index + 1;

        public void Clear()
        {
            Index = -1;
        }
    }
}