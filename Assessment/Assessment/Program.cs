internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Enter a string");
        string word=Console.ReadLine();
        string reverse = "";

        for(int i=word.Length-1; i>=0; i--)
            reverse += word[i];

        Console.WriteLine(word.Equals(reverse,StringComparison.OrdinalIgnoreCase) ? 
            $"{word} is a palindrome" : $"{word} is not a palindrome");
    }
}