internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Enter the value of x");
        int x=int.Parse(Console.ReadLine());
        Console.WriteLine("Enter the value of y");
        int y=int.Parse(Console.ReadLine());

        Boolean result=false;
        if(x<y) result=true;
        Console.WriteLine($"The result of whether x is less than y {result}");
    }
}