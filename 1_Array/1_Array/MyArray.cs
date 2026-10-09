using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1_Array
{
    internal class MyArray
    {
        private static Random rnd = new Random();

        public static int[] InitArray(int N)
        {
            int[] array = new int[N];

            for (int i = 0; i < N; i++)
            {
                array[i] = rnd.Next(1, 100);
            }

            return array;
        }

        public static bool SumArrays(int[] arr1, int[] arr2)
        {
            if (arr1.Length != arr2.Length) return false;
            else
            {
                for (int i = 0; i < arr1.Length; i++)
                {
                    arr1[i] += arr2[i];
                }
                return true;
            }
        }

        public static int[] MultArr(int[] arr, int n)
        {
            for (int i = 0; i < arr.Length; i++) arr[i] *= n;
            return arr;
        }

        public static void IdentElements(int[] arr1, int[] arr2)
        {
            Dictionary<int, bool> match = new Dictionary<int, bool>();

            for (int i = 0; i < arr1.Length; i++)
            {
                if (!match.ContainsKey(arr1[i])) match[arr1[i]] = false;
            }
            for (int i = 0; i < arr2.Length; i++)
            {

                if (match.ContainsKey(arr2[i]))
                {
                    match[arr2[i]] = true;
                }
            }

            Console.WriteLine();
            foreach (var pair  in match)
            {
                if (pair.Value) Console.Write($"{pair.Key} ");
            }

        }

        public static void PrintArray(int[] arr) => Console.WriteLine($"{String.Join(" ", arr)}");

        public static void SortByDesc(int[] arr)
        {
            int temp;
            for(int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = arr.Length - 1; j > 0 + i; j--)
                {
                    if (arr[j] > arr[j - 1])
                    {
                        temp = arr[j];
                        arr[j] = arr[j - 1];
                        arr[j - 1] = temp;
                    }
                }
            }
        }

        public static void AverageValue(int[] arr)
        {
            double value = (double) arr.Sum() / arr.Length;
            Console.WriteLine($"Среднее значение = {value}");
        }

        public static void MinValue(int[] arr)
        {
            int min = int.MaxValue;
            for (int i = 0; i < arr.Length;  i++)
            {
                if ( arr[i] < min ) min = arr[i];
            }
            Console.WriteLine($"Минимальное значение: {min}");
        }

        public static void MaxValue(int[] arr)
        {
            int max = int.MinValue;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] > max) max = arr[i];
            }
            Console.WriteLine($"Максимальное значение: {max}");
        }
    }
}
