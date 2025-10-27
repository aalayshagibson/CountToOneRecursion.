/*
* Program: CountToOneRecursion
* Author: Aalaysha Gibson
* Course: CST-250 – Recursion Activity
* Date: October 264 2025
*/

using System;

namespace CountToOneRecursion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Count To One (Recursion Demo) ===");
            Console.Write("Enter a positive integer: ");

            if (int.TryParse(Console.ReadLine(), out int number))
            {
                int steps = 0;
                int result = Utility.CountToOne(number, ref steps);

                Console.WriteLine($"\nFinal result: {result}");
                Console.WriteLine($"Total recursive calls: {steps}");
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
