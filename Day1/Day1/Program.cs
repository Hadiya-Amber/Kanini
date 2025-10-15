internal class Program
{
    public static void first()
    {
        Console.WriteLine("Enter a number");
        int num = int.Parse(Console.ReadLine());

        int last = num % 10;
        int first = num;

        while (first > 10)
        {
            first /= 10;
        }
        Console.WriteLine("First digit is"+" "+first);
        Console.WriteLine("Last digit is"+" "+last);
    }
}