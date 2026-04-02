using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dron_Lab4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.OutputEncoding = System.Text.Encoding.UTF8;

         
            Console.WriteLine("=== ЗАВДАННЯ 1 (Одномірний масив) ===");
            Console.Write("Введіть розмір масиву n: ");
            int n = int.Parse(Console.ReadLine());
            double[] array = new double[n];

            
            Random rnd = new Random();
            for (int i = 0; i < n; i++)
            {
                array[i] = Math.Round(rnd.NextDouble() * 20 - 10, 2); 
            }

            Console.WriteLine("\nПочатковий масив: " + string.Join("  ", array));

            
            Console.Write("\nВведіть число С: ");
            double C = double.Parse(Console.ReadLine());
            int countLessC = 0;
            foreach (double x in array)
            {
                if (x < C) countLessC++;
            }
            Console.WriteLine($"Елементів менших за {C}: {countLessC}");

            
            int lastNeg = -1;
            for (int i = 0; i < n; i++)
            {
                if (array[i] < 0) lastNeg = i;
            }

            double sumInt = 0;
            if (lastNeg != -1)
            {
                for (int i = lastNeg + 1; i < n; i++)
                {
                    sumInt += (int)array[i]; 
                }
                Console.WriteLine($"Сума цілих частин після останнього від'ємного: {sumInt}");
            }
            else
            {
                Console.WriteLine("Від'ємних чисел немає.");
            }

            
            double maxVal = array[0];
            for (int i = 1; i < n; i++)
            {
                if (array[i] > maxVal) maxVal = array[i];
            }
            Console.WriteLine($"\nМаксимальний елемент: {maxVal}");

            
            double[] result = new double[n];
            int index = 0;
            double threshold = Math.Abs(maxVal * 0.2); 

           
            for (int i = 0; i < n; i++)
            {
                if (Math.Abs(array[i] - maxVal) <= threshold)
                {
                    result[index++] = array[i];
                }
            }

            
            for (int i = 0; i < n; i++)
            {
                if (Math.Abs(array[i] - maxVal) > threshold)
                {
                    result[index++] = array[i];
                }
            }

            Console.WriteLine("Масив після перетворення: " + string.Join("  ", result));

           
            Console.WriteLine("\n Завдання 2 (Матриця)");
            int[,] matrix = {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 }
            };

         
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }

            
            Console.WriteLine($"Елемент 3-го стовпця: {matrix[0, 2]}");

           
            Console.WriteLine($"Будь-який елемент [1,1]: {matrix[1, 1]}");

            Console.WriteLine("\nРоботу завершено. Натисніть Enter...");
            Console.ReadLine();
        }
    }
}