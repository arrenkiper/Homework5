using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library;

namespace Homework5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.Unicode;
            Console.OutputEncoding = Encoding.Unicode;

            Random rand = new Random();
            const int LENGTH = 100, MIN = 100, MAX = 900;

            double arraySumm = 0;
            double arraySummBetween = 0;
            int arrayLessThenAverageCount = 0;
            int arrayNumbersBetweenCount = 0;
            bool isNumberContained = false;
            // 1
            {
                ConsoleLibrary.separator();
                int[] array = ArrayLibrary.createArray(rand, LENGTH, MIN, MAX);
                ArrayLibrary.printArray(array);

                int arrayBiggestNumber = array[0];
                int arraySmallestNumber = array[0];
                int arraySecondBiggestNumber = MIN;

                /* a / b / с / d / e / g / k */
                ConsoleLibrary.separator();
                for (int i = 0; i < array.Length; i++)
                {
                    if (array[i] > 500)
                    {
                        Console.Write(array[i] + "; "); // a
                    }
                    arraySumm += array[i];
                }
                double arrayAverage = arraySumm / array.Length;
                Console.WriteLine();
                ConsoleLibrary.separator();
                Console.WriteLine("Сума усіх чисел масиву -> " + arraySumm); // b
                ConsoleLibrary.separator();
                Console.WriteLine("Середнє арифметичне масиву -> " + arrayAverage); // c
                ConsoleLibrary.separator();
                Console.WriteLine("Числа кратні п'яти:"); // e
                for (int i = 0; i < array.Length; i++)
                {
                    if (array[i] < arrayAverage)
                    {
                        arrayLessThenAverageCount++;
                    }
                    if (array[i] % 5 == 0)
                    {
                        Console.Write(array[i] + "; ");
                    }
                    if (array[i] < arraySmallestNumber) // g
                    {
                        arraySmallestNumber = array[i];
                    }
                    else if (array[i] > arrayBiggestNumber)
                    {
                        arraySecondBiggestNumber = arrayBiggestNumber;
                        arrayBiggestNumber = array[i];
                    }
                    else if (arraySecondBiggestNumber < array[i] && array[i] < arrayBiggestNumber) // k
                    {
                        arraySecondBiggestNumber = array[i];
                    }
                }
                Console.WriteLine();
                ConsoleLibrary.separator();
                Console.WriteLine("Кількість чисел, що менші за середнє арифметичне -> " + arrayLessThenAverageCount); // d
                ConsoleLibrary.separator();
                Console.WriteLine($"Мінімальне число масиву -> {arraySmallestNumber}\nМаксимальне число масиву -> {arrayBiggestNumber}\nДруге найбільше число масиву -> {arraySecondBiggestNumber}"); /* g / k */
                ConsoleLibrary.separator();
                /* f / h / i / j / l */
                Console.WriteLine("Парні числа масиву:"); // f
                for (int i = 0; i < array.Length; i++)
                {
                    if (array[i] % 2 == 0) // f
                    {
                        Console.Write(array[i] + "; ");
                    }
                    if (array[i] >= 500 && array[i] <= 600) // h
                    {
                        arrayNumbersBetweenCount++;
                    }
                    if (array[i] >= 100 && array[i] <= 200) // j
                    {
                        arraySummBetween += array[i];
                    }
                    if (array[i] == 899) // i
                    {
                        isNumberContained = true;
                    }
                }
                Console.WriteLine();
                ConsoleLibrary.separator();
                Console.WriteLine("Кількість чисел в діапазоні від 500 до 600 -> " + arrayNumbersBetweenCount); // h
                ConsoleLibrary.separator();
                Console.WriteLine("Сума чисел в діапазоні від 100 до 200 -> " + arraySummBetween); // j
                ConsoleLibrary.separator();
                if (isNumberContained)  // i
                {
                    Console.WriteLine("Число 899 знаходиться в даному масиві");
                }
                else
                {
                    Console.WriteLine("Числа 899 немає в даному масиві");
                }
                ConsoleLibrary.separator();
                Console.WriteLine("Числа що містять у собі 7: "); // l
                for (int i = 0; i < array.Length; i++)
                {
                    int num = array[i];
                    while (num > 0)
                    {
                        if (num % 10 == 7)
                        {
                            Console.Write(array[i] + "; ");
                            break;
                        }
                        num /= 10;
                    }
                }
                Console.WriteLine();
                ConsoleLibrary.separator();
            }
        }
    }
}
