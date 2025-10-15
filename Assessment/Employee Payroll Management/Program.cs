using Employee_Payroll_Management;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Enter the details");
        Console.WriteLine("Enter the type of Employee(Permanent/Temporary):");
        string type=Console.ReadLine();
        Console.WriteLine("Employee Id : ");
        int id=int.Parse(Console.ReadLine());
        Console.WriteLine("Employee Name");
        string name=Console.ReadLine();

        if (type.Equals("Permanent", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Basic Salary : ");
            float basic = float.Parse(Console.ReadLine());

            PermanentEmployee pe = new PermanentEmployee();
            pe.CalculateSalary(id, name, basic);
            pe.Display();
        }
        else if (type.Equals("Temporary", StringComparison.OrdinalIgnoreCase))
        {
            TemporaryEmployee te = new TemporaryEmployee();
            te.CalculateSalary(id, name, 0);
            te.display();
        }
        else
        {
            Console.WriteLine("Invalid employee type");
        }
    }
}