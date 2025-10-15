internal class Program
{
    private static void Main(string[] args)
    {
        //string input = "C:\\Users\\HP\\Desktop\\Kanini.txt.txt";
        string input = "Kanini.txt";
        string output = "count.txt";
        if (!File.Exists(input))
        {
            Console.WriteLine("Input file not found");
            return;
        }
        string content=File.ReadAllText(input);
        Console.WriteLine("Enter the word to be searched");
        string word=Console.ReadLine();        
        int count = 0;
        foreach (var w in content.Split(new char[] { ' ', '.', ',', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries))
            if (w.Equals(word, StringComparison.OrdinalIgnoreCase)) count++;
        string result = count > 0 ? $"{word} is available {count} times" : $"{word} is not available";
        File.WriteAllText(output, result );
        Console.WriteLine("Count is displayed in count.txt");
    }
}