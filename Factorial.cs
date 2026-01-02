using System;

namespace FibonacciFactorial
{
    public class Factorial
    {
        // Method to calculate factorial
        public static long CalculateFactorial(int n)
        {
            if (n == 0 || n == 1)
                return 1;

            long fact = 1;
            for (int i = 1; i <= n; i++)
            {
                fact *= i;
            }
            return fact;
        }

        static void Main(string[] args)
        {
            // Ask user for input to calculate factorial
            Console.WriteLine("Enter a number to calculate its factorial:");
            int number = int.Parse(Console.ReadLine());

            long result = CalculateFactorial(number);
            Console.WriteLine($"Factorial of {number} is: {result}");
        }
    }
}