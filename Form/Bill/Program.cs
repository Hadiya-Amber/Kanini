internal class Program
{
    private static void Main(string[] args)
    {      
        Console.WriteLine("Enter the number of pizzas bought");
        int numPizza=int.Parse(Console.ReadLine());
        int Pizza = numPizza * 200;
        Console.WriteLine("Enter the number of puffs bought");
        int numPuff = int.Parse(Console.ReadLine());
        int Puff = numPuff * 40;
        Console.WriteLine("Enter the number of pepsi bought");
        int numPepsi= int.Parse(Console.ReadLine());
        int Pepsi = numPepsi * 120;
        double total=Pizza+Puff+Pepsi;
        double gst = total * 12 / 100;
        double cess = total * 5 / 100;
        Console.WriteLine("Cost of Pizzas:" + Pizza);
        Console.WriteLine("Cost of Puffs:" + Puff);
        Console.WriteLine("Cost of Pepsis"+Pepsi);
        Console.WriteLine("GST12%:" + gst);
        Console.WriteLine("CESS 5% :" + cess);
        Console.WriteLine("Total Price:" + total);
    }
}