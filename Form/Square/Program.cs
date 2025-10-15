internal class Program
{
    private static void Main(string[] args)
    {
        static double FindSquare(double x)
        {
            return x * x;
        }
        static double FindCube(double x)
        {
            return x*x*x;
        }
        Console.WriteLine("Enter a number");
        double res=Convert.ToDouble(Console.ReadLine());
        Console.WriteLine($"Square of {res} is {FindSquare(res)}");
        Console.WriteLine($"Cube of {res} is {FindCube(res)}");
    }
}