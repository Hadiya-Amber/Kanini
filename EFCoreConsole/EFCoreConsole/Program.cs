using EFCoreConsole.Models;

namespace EFCoreConsole {
    internal class Program
    {
        private static void Main(string[] args)
        {
            KaniniTrainingDbContext kani=new KaniniTrainingDbContext();
            //kani.Employees.AddRange(
            //    new Employee { Name = "Alice", Department = "Finance" },
            //    new Employee { Name = "Bob", Department = "Marketing" }
            //    );
            //kani.SaveChanges();
            //Console.WriteLine("New employee added successfully.\n");

            bool aliceExists = kani.Employees.Any(e => e.Name == "Alice" && e.Department == "Finance");
            bool bobExists = kani.Employees.Any(e => e.Name == "Bob" && e.Department == "Marketing");

            if (!aliceExists)
                kani.Employees.Add(new Employee { Name = "Alice", Department = "Finance" });

            if (!bobExists)
                kani.Employees.Add(new Employee { Name = "Bob", Department = "Marketing" });

            kani.SaveChanges();
            Console.WriteLine("Employees added (if not already present).\n");
            foreach (Employee emp in kani.Employees)
            {
                Console.WriteLine(emp.EmployeeId+" "+ emp.Name+" "+ emp.Department);
            }
        }
    }
}