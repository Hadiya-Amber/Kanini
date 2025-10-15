using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    // File: FibonacciCalculator.cs
    public class FibonacciCalculator
    {
        // Returns the nth Fibonacci number
        public int GetFibonacci(int n)
        {
            if (n < 0)
                throw new ArgumentException("Input must be non-negative");

            if (n == 0) return 0;
            if (n == 1) return 1;

            int a = 0, b = 1, result = 0;

            for (int i = 2; i <= n; i++)
            {
                result = a + b;
                a = b;
                b = result;
            }

            return result;
        }
    }

}
