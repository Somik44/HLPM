using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1_Array
{
    internal class RemoveArray
    {
        private static Random rnd = new Random();

        public static void Reverse(int N)
        {
            int[] arr = new int[N];
            for (int i = 0; i < N; i++)
            {
                arr[i] = rnd.Next(1, 100);
            }

            if (N % 2 == 0) PrintArray(arr, true);
            else PrintArray(arr, false);

            int temp;
            if (N % 2 == 0)
            {
                for (int i = 0; i < N / 2; i++)
                {
                    temp = arr[i];
                    arr[i] = arr[i + N / 2];
                    arr[i + N / 2] = temp;
                }
            }
            else
            {
                for (int i = 0; i < N / 2; i++)
                {
                    temp = arr[i];
                    arr[i] = arr[i + N / 2 + 1];
                    arr[i + N / 2 + 1] = temp;
                }

            }

            if (N % 2 == 0) PrintArray(arr, true);
            else PrintArray(arr, false);
        }

        private static void PrintArray(int[] arr, bool even)
        {
            if (even)
            {
                Console.WriteLine();
                for (int i = 0; i < arr.Length / 2; i++) Console.Write($"{arr[i]}, ");
                Console.Write("| ");
                for (int i = arr.Length / 2; i < arr.Length; i++)
                {
                    if (i != arr.Length - 1) Console.Write($"{arr[i]}, ");
                    else Console.Write($"{arr[i]}");
                }
            }
            else
            {
                Console.WriteLine();
                for (int i = 0; i < arr.Length / 2; i++) Console.Write($"{arr[i]}, ");
                Console.Write($"| {arr[arr.Length/2]}, | ");
                for (int i = arr.Length / 2 + 1; i < arr.Length; i++)
                {
                    if (i != arr.Length - 1) Console.Write($"{arr[i]}, ");
                    else Console.Write($"{arr[i]}");
                }
            }
        }
    }
}
