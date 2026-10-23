using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2
{
    public class DoublyNode<T>
    {
        public DoublyNode(T data)
        {
            Data = data;
        }
        public T Data { get; set; }
        public DoublyNode<T> Previous { get; set; }
        public DoublyNode<T> Next { get; set; }
    }

    internal class Deque<T>
    {
        DoublyNode<T>? head;
        private DoublyNode<T>? tail;

        public Deque()
        {
            head = null;
            tail = null;
        }

        public void AddFirst(T n)
        {
            DoublyNode<T> newNode = new DoublyNode<T>(n);

            if (head == null)
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                newNode.Next = head;
                head.Previous = newNode;
                head = newNode;
            }
        }

        public void AddLast(T n)
        {
            DoublyNode<T> newNode = new DoublyNode<T>(n);

            if (head == null)
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                newNode.Previous = tail;
                tail.Next = newNode;
                tail = newNode;
            }
        }

        public List<int> NumberInQueue(T n)
        {
            int index = 0;
            var nowNode = head;

            List<int> numbers = new List<int>();

            while (nowNode != null)
            {
                if (EqualityComparer<T>.Default.Equals(nowNode.Data, n)) numbers.Add(index);
                index++;
                nowNode = nowNode.Next;
            }

            return numbers;
        }

        public void RemoveFirst()
        {
            if (head == null) return;

            if (head == tail)
            {
                head = null;
                tail = null;
                return;
            }

            head = head.Next;
            head.Previous = null;
        }

        public void RemoveLast()
        {
            if (tail == null) return;

            if (head == tail)
            {
                head = null;
                tail = null;
                return;
            }

            tail = tail.Previous;
            tail.Next = null;
        }

        public void RemoveByValue(T n)
        {
            var nowNode = head;

            while (nowNode != null)
            {
                if (EqualityComparer<T>.Default.Equals(nowNode.Data, n))
                {
                    if (nowNode == head) RemoveFirst();
                    else if (nowNode == tail) RemoveLast();
                    else
                    {
                        nowNode.Previous.Next = nowNode.Next;
                        nowNode.Next.Previous = nowNode.Previous;
                        nowNode.Next = null;
                        nowNode.Previous = null;
                    }

                    Console.WriteLine("Ok");
                    return;
                }

                nowNode = nowNode.Next;
            }

            Console.WriteLine("Not Found");
        }

        public void PrintQueue()
        {
            var nowNode = head;

            while (nowNode != null)
            {
                Console.Write($"{nowNode.Data} ");
                nowNode = nowNode.Next;
            }
        }
    }
}