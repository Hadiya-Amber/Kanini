internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Enter a string");
        string sent=Console.ReadLine();
        string[] ar = sent.Split(" ");
        string str = "";
        for(int i=ar.Length-1; i>=0; i--)
        {
            str += ar[i] + " ";
        }
        Console.WriteLine(str);

    }
}