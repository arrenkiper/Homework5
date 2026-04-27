using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    public class ArrayLibrary
    {
        public static int[] createArray(Random rand, int length, int min, int max)
        {
            int [] array = new int[length];
            for (int i = 0; i < length; i++)
            {
                array[i] = rand.Next(min, max + 1);
            }
            return array;
        }
        public static void printArray(int[] array)
        {
            Console.WriteLine(string.Join("; ", array));
        }
    }
}
