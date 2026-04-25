using System;
using System.Linq;

namespace _02_Array
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();

            int[] arr = new int[10];

    
            Console.WriteLine("Масив:");
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = random.Next(1, 20);
                Console.Write(arr[i] + " ");
            }
            Console.WriteLine();

            // ===== Завдання 1 =====
            int evenCount = 0;
            int oddCount = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] % 2 == 0)
                    evenCount++;
                else
                    oddCount++;
            }

            int uniqueCount = arr.Distinct().Count();

            Console.WriteLine("\nЗавдання 1:");
            Console.WriteLine($"Парні: {evenCount}");
            Console.WriteLine($"Непарні: {oddCount}");
            Console.WriteLine($"Унікальні: {uniqueCount}");

            // ===== Завдання 2 =====
            Console.Write("\nВведіть число: ");
            int userValue = int.Parse(Console.ReadLine());

            int countLess = 0;

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] < userValue)
                    countLess++;
            }

            Console.WriteLine($"Кількість елементів менших за {userValue}: {countLess}");
        }
    }
}