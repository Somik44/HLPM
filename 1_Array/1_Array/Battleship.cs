using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace _1_Array
{
    internal class Battleship
    {
        private const int ArrayLenght = 10;
        private const int ArrayHeight = 10;
        private int[,] Arr = new int[ArrayHeight, ArrayLenght];
        Random Rnd = new Random();

        int[] shipsLen = new int[4] { 4, 3, 2, 1 };
        int[] shipsCount = new int[4] { 1, 2, 3, 4 };

        public void SetMap()
        {
            for (int i = 0; i < shipsCount.Length; i++)
            {
                for (int j = 0; j < shipsCount[i]; j++)
                {
                    SetShip(shipsLen[i]);
                }
            }
            PrintMap();
        }

        private bool CanPlace(int row, int col, int length, bool vertical)
        {
            int endRow = vertical ? row + length - 1 : row;
            int endCol = vertical ? col : col + length - 1;

            int rMin = Math.Max(0, row - 1);
            int rMax = Math.Min(ArrayHeight - 1, endRow + 1);
            int cMin = Math.Max(0, col - 1);
            int cMax = Math.Min(ArrayLenght - 1, endCol + 1);

            for (int r = rMin; r <= rMax; r++)
                for (int c = cMin; c <= cMax; c++)
                    if (Arr[r, c] == 1) return false;

            return true;
        }

        private void PlaceShip(int row, int col, int length, bool vertical)
        {
            for (int i = 0; i < length; i++)
            {
                if (vertical) Arr[row + i, col] = 1;
                else Arr[row, col + i] = 1;
            }
        }

        private void SetShip(int shipLength)
        {
            while (true)
            {
                int row = Rnd.Next(0, ArrayHeight);
                int col = Rnd.Next(0, ArrayLenght);

                bool canVertical = row + shipLength <= ArrayHeight;
                bool canHorizontal = col + shipLength <= ArrayLenght;

                if (!canVertical && !canHorizontal) continue;

                bool vertical = canVertical && canHorizontal ? Rnd.Next(2) == 0 : canVertical;

                if (!CanPlace(row, col, shipLength, vertical)) continue;

                PlaceShip(row, col, shipLength, vertical);
                return;
            }
        }
        private void PrintMap()
        {
            for (int r = 0; r < ArrayHeight; r++)
            {
                for (int c = 0; c < ArrayLenght; c++)
                {
                    Console.Write($"{Arr[r, c]} ");
                }
                Console.WriteLine();
            }
        }
    }
    
}
