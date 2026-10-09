using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace _1_Array
{
    internal class ArrayWithRepeats
    {
        private int[] Arr;
        private const int ArraySize = 1000;
        private Random rnd = new Random();
        private Dictionary<int, int> repeats;

        public void InitArray()
        {
            Arr = new int[ArraySize];
            repeats = new Dictionary<int, int>();

            for (int i = 0; i < ArraySize; i++)
            {
                int num = rnd.Next(1, 11);
                Arr[i] = num;

                if (repeats.ContainsKey(num)) repeats[num]++;
                else repeats[num] = 1;
            }

            PrintRepeats();

            var mostFrequent = repeats.OrderByDescending(kvp => kvp.Value).First();
            Console.WriteLine($"\nСамое частое число: {mostFrequent.Key} (встретилось {mostFrequent.Value} раз)");

            TestPerformance(mostFrequent.Key);
        }

        private void TestPerformance(int target)
        {
            Stopwatch sw = new Stopwatch();

            sw.Start();
            int[] res1 = Method1(target);
            sw.Stop();
            long time1 = sw.ElapsedTicks;
            Console.WriteLine($"\nMethod1 (Array.Resize): {time1} тиков ({sw.ElapsedMilliseconds} мс)");


            sw.Restart();
            int[] res2 = Method2(target);
            sw.Stop();
            long time2 = sw.ElapsedTicks;
            Console.WriteLine($"Method2 (Новый массив): {time2} тиков ({sw.ElapsedMilliseconds} мс)");

            sw.Restart();
            int[] res3 = Method3(target);
            sw.Stop();
            long time3 = sw.ElapsedTicks;
            Console.WriteLine($"Method3 (Write Index): {time3} тиков ({sw.ElapsedMilliseconds} мс)");
        }

        private int[] Method1(int max)
        {
            int[] newArr = Arr.ToArray();

            for (int i = 0; i < newArr.Length; i++)
            {
                if (newArr[i] == max)
                {
                    for (int j = i + 1; j < newArr.Length; j++)
                    {
                        newArr[j - 1] = newArr[j];
                    }
                    Array.Resize(ref newArr, newArr.Length - 1);
                    i--;
                }
            }

            return newArr;
        }

        private int[] Method2(int max)
        {
            int[] newArr = new int[Arr.Length - repeats[max]];
            int ind = 0;

            for (int i = 0; i < Arr.Length; i++)
            {
                if (Arr[i] != max) newArr[ind++] = Arr[i];
                if (ind == newArr.Length) break;
            }

            return newArr;
        }

        private int[] Method3(int max)
        {
            int[] newArr = Arr.ToArray();
            int writeIdx = 0;

            for (int readIdx = 0; readIdx < newArr.Length; readIdx++)
            {
                if (newArr[readIdx] != max)
                {
                    newArr[writeIdx] = newArr[readIdx];
                    writeIdx++;
                }
            }

            Array.Resize(ref newArr, writeIdx);
            return newArr;
        }

        private void PrintRepeats()
        {
            var sorted = repeats.OrderBy(pair => pair.Key);

            foreach (var repeat in sorted)
            {
                Console.WriteLine($"Число: {repeat.Key} Повторов: {repeat.Value}");
            }
        }
    }
}