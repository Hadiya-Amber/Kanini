using Inheritance;

public class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Enter care make : ");
        string make=Console.ReadLine();
        Console.WriteLine("Enter car model : ");
        string model=Console.ReadLine();
        Console.WriteLine("Enter car year : ");
        int year=int.Parse( Console.ReadLine());

        Console.WriteLine("Enter motorcycle make : ");
        Console.ReadLine();
        Console.WriteLine("Enter motocycle model : ");
        Console.ReadLine();
        Console.WriteLine("Enter motorcycle year : ");
        Console.ReadLine();

        Car c=new Car(make,model,year);
        c.GetInfo();
        Console.WriteLine($"Car : {c.year} {c.make} {c.model}");
        Motorcycle m = new Motorcycle(make, model, year);
        m.GetInfo();
        Console.WriteLine($"Motorcycle : {m.year} {m.make} {m.model}");
    }
}