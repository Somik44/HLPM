using System;
using System.Collections.Generic;

namespace Lab_2
{
    internal class Queue
    {
        private List<int> Values = new List<int>();

        public void Push(int n)
        {
            Values.Add(n);
        }

        public int Pop()
        {
            int value = Values[0];
            Values.RemoveAt(0);
            return value;
        }

        public int Front()
        {
            return Values[0];
        }

        public int Size() => Values.Count;

        public void Clear()
        {
            Values.Clear();
        }
    }
}