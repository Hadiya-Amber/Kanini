// File: Program.cs
class Program
{
    static void Main(string[] args)
    {
        var calculator = new FibonacciCalculator();

        Console.Write("Enter a number: ");
        if (int.TryParse(Console.ReadLine(), out int n))
        {
            int fib = calculator.GetFibonacci(n);
            Console.WriteLine($"Fibonacci({n}) = {fib}");
        }
        else
        {
            Console.WriteLine("Invalid input.");
        }

        Console.ReadKey();
    }
}
