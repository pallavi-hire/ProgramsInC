using System;

namespace FibonacciSeries
{
    class Fibonacci
    {
        static void Main(string[] args)
        {
            // Ask the user for how many Fibonacci numbers they want
            Console.WriteLine("Enter the number of terms for Fibonacci series:");
            int terms = int.Parse(Console.ReadLine());

            // Calling the method to print Fibonacci series
            CalculateFibonacci(terms);
        }

        static void CalculateFibonacci(int n)
        {
            int first = 0, second = 1, next;

            Console.WriteLine("Fibonacci Series:");

            // If user entered 0 or 1
            if (n == 0)
                return;
            else if (n == 1)
                Console.WriteLine(first);
            else
            {
                // Print first two numbers
                Console.Write(first + " " + second + " ");

                // Generate the rest of the Fibonacci series
                for (int i = 2; i < n; i++)
                {
                    next = first + second;
                    Console.Write(next + " ");
                    first = second;
                    second = next;
                }
            }
        }
    }
}