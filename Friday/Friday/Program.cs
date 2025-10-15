internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Enter first name");
        string first=Console.ReadLine();
        Console.WriteLine("Enter last name");
        string last=Console.ReadLine();
        string full=string.Concat(first, last);
        //Console.WriteLine(first+" "+last);
        Console.WriteLine($"Full name : {full}");
    }
}