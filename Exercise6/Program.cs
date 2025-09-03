using System;
using System.Collections.Generic;

namespace Exercise6
{
    internal class Program
    {
        
        static Dictionary<int, long> memo = new Dictionary<int, long>();

        // Recursive Fibonacci with memoization
        static long Fibonacci(int n)
        {
            if (n <= 1)
                return n;

            // Check if its already computed
            if (memo.ContainsKey(n))
                return memo[n];

            // compute and store in dictionary
            long value = Fibonacci(n - 1) + Fibonacci(n - 2);
            memo[n] = value;

            return value;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Fibonacci sequence with recursion + memoization:");
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"Fib({i}) = {Fibonacci(i)}");
            }
        }
    }
}
