using DbFirstConsole.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        using var context = new KaniniTrainingDbContext();

        while (true)
        {
            Console.WriteLine("\n=== Kanini Employee Training Console ===");
            Console.WriteLine("1. Add New Employee");
            Console.WriteLine("2. Assign Training (SessionId + Score)");
            Console.WriteLine("3. View All Employee Trainings");
            Console.WriteLine("4. View Employees and Avg Score");
            Console.WriteLine("5. Update Employee Details");
            Console.WriteLine("6. Update Training Score");
            Console.WriteLine("7. Delete Employee");
            Console.WriteLine("8. Delete Training Record");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddEmployee(context);
                    break;
                case "2":
                    AssignTraining(context);
                    break;
                case "3":
                    ViewAllTrainings(context);
                    break;
                case "4":
                    ViewEmployeeScores(context);
                    break;
                case "5":
                    UpdateEmployee(context);
                    break;
                case "6":
                    UpdateTrainingScore(context);
                    break;
                case "7":
                    DeleteEmployee(context);
                    break;
                case "8":
                    DeleteTraining(context);
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("❌ Invalid option. Try again.");
                    break;
            }
        }
    }

    // CREATE Employee
    static void AddEmployee(KaniniTrainingDbContext context)
    {
        Console.Write("Enter employee name: ");
        string name = Console.ReadLine();

        Console.Write("Enter department: ");
        string dept = Console.ReadLine();

        var emp = new Employee
        {
            Name = name,
            Department = dept
        };

        context.Employees.Add(emp);
        context.SaveChanges();

        Console.WriteLine("✅ Employee added successfully.");
    }

    // CREATE Training
    static void AssignTraining(KaniniTrainingDbContext context)
    {
        Console.Write("Enter Employee ID: ");
        if (!int.TryParse(Console.ReadLine(), out int empId))
        {
            Console.WriteLine("❌ Invalid Employee ID.");
            return;
        }

        var emp = context.Employees.Find(empId);
        if (emp == null)
        {
            Console.WriteLine("❌ Employee not found.");
            return;
        }

        Console.Write("Enter Session ID: ");
        if (!int.TryParse(Console.ReadLine(), out int sessionId))
        {
            Console.WriteLine("❌ Invalid Session ID.");
            return;
        }

        Console.Write("Enter Score (0-100): ");
        if (!int.TryParse(Console.ReadLine(), out int score) || score < 0 || score > 100)
        {
            Console.WriteLine("❌ Invalid score.");
            return;
        }

        var training = new EmployeeTraining
        {
            EmployeeId = empId,
            SessionId = sessionId,
            Score = score
        };

        context.EmployeeTrainings.Add(training);
        context.SaveChanges();

        Console.WriteLine("✅ Training assigned.");
    }

    // READ - All trainings
    static void ViewAllTrainings(KaniniTrainingDbContext context)
    {
        var trainings = context.EmployeeTrainings
            .Include(t => t.Employee)
            .ToList();

        Console.WriteLine("\n--- All Training Records ---");
        foreach (var t in trainings)
        {
            Console.WriteLine($"EmpID: {t.EmployeeId} | Name: {t.Employee?.Name} | Dept: {t.Employee?.Department} | Session: {t.SessionId} | Score: {t.Score}");
        }
    }

    // READ - Avg scores
    static void ViewEmployeeScores(KaniniTrainingDbContext context)
    {
        var scoreData = context.Employees
            .Include(e => e.EmployeeTrainings)
            .ToList();

        Console.WriteLine("\n--- Employee Avg Scores ---");
        foreach (var emp in scoreData)
        {
            var scores = emp.EmployeeTrainings.Select(t => t.Score ?? 0);
            double avg = scores.Any() ? scores.Average() : 0;

            Console.WriteLine($"{emp.EmployeeId} | {emp.Name} ({emp.Department}) → Trainings: {scores.Count()}, Avg Score: {avg:F2}");
        }
    }

    // UPDATE Employee
    static void UpdateEmployee(KaniniTrainingDbContext context)
    {
        Console.Write("Enter Employee ID to update: ");
        if (!int.TryParse(Console.ReadLine(), out int empId))
        {
            Console.WriteLine("❌ Invalid ID.");
            return;
        }

        var emp = context.Employees.Find(empId);
        if (emp == null)
        {
            Console.WriteLine("❌ Employee not found.");
            return;
        }

        Console.Write($"Enter new name (leave blank to keep '{emp.Name}'): ");
        string newName = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newName))
            emp.Name = newName;

        Console.Write($"Enter new department (leave blank to keep '{emp.Department}'): ");
        string newDept = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newDept))
            emp.Department = newDept;

        context.SaveChanges();
        Console.WriteLine("✅ Employee updated.");
    }

    // UPDATE Training Score
    static void UpdateTrainingScore(KaniniTrainingDbContext context)
    {
        Console.Write("Enter Training ID to update: ");
        if (!int.TryParse(Console.ReadLine(), out int trainingId))
        {
            Console.WriteLine("❌ Invalid ID.");
            return;
        }

        var training = context.EmployeeTrainings.Find(trainingId);
        if (training == null)
        {
            Console.WriteLine("❌ Training not found.");
            return;
        }

        Console.Write($"Enter new score (0-100, current: {training.Score}): ");
        if (!int.TryParse(Console.ReadLine(), out int score) || score < 0 || score > 100)
        {
            Console.WriteLine("❌ Invalid score.");
            return;
        }

        training.Score = score;
        context.SaveChanges();
        Console.WriteLine("✅ Training score updated.");
    }

    // DELETE Employee
    static void DeleteEmployee(KaniniTrainingDbContext context)
    {
        Console.Write("Enter Employee ID to delete: ");
        if (!int.TryParse(Console.ReadLine(), out int empId))
        {
            Console.WriteLine("❌ Invalid ID.");
            return;
        }

        var emp = context.Employees
                         .Include(e => e.EmployeeTrainings)
                         .FirstOrDefault(e => e.EmployeeId == empId);

        if (emp == null)
        {
            Console.WriteLine("❌ Employee not found.");
            return;
        }

        // Remove related trainings first
        context.EmployeeTrainings.RemoveRange(emp.EmployeeTrainings);
        context.Employees.Remove(emp);

        context.SaveChanges();
        Console.WriteLine("✅ Employee deleted.");
    }

    // DELETE Training
    static void DeleteTraining(KaniniTrainingDbContext context)
    {
        Console.Write("Enter Training ID to delete: ");
        if (!int.TryParse(Console.ReadLine(), out int trainingId))
        {
            Console.WriteLine("❌ Invalid ID.");
            return;
        }

        var training = context.EmployeeTrainings.Find(trainingId);
        if (training == null)
        {
            Console.WriteLine("❌ Training not found.");
            return;
        }

        context.EmployeeTrainings.Remove(training);
        context.SaveChanges();
        Console.WriteLine("✅ Training record deleted.");
    }
}
