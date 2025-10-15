using CodeFirstConsole.Models;

public class TaskService
{
    private readonly TaskDbContext _context = new();

    public void AddTask()
    {
        Console.Write("Title: ");
        string title = Console.ReadLine()!;
        Console.Write("Description: ");
        string? desc = Console.ReadLine();
        Console.Write("Due Date (yyyy-mm-dd): ");
        DateTime dueDate = DateTime.Parse(Console.ReadLine()!);
        Console.Write("Priority (Low/Medium/High): ");
        string priority = Console.ReadLine()!;

        var task = new TaskItem
        {
            Title = title,
            Description = desc,
            DueDate = dueDate,
            Priority = priority
        };

        _context.Tasks.Add(task);
        _context.SaveChanges();
        Console.WriteLine("✅ Task added.\n");
    }

    public void ListTasks(bool onlyPending = false)
    {
        var tasks = onlyPending
            ? _context.Tasks.Where(t => !t.IsCompleted).OrderBy(t => t.DueDate).ToList()
            : _context.Tasks.OrderBy(t => t.DueDate).ToList();

        if (!tasks.Any())
        {
            Console.WriteLine("No tasks found.\n");
            return;
        }

        foreach (var task in tasks)
        {
            Console.WriteLine($"[{task.Id}] {task.Title} - Due: {task.DueDate.ToShortDateString()}, " +
                              $"Priority: {task.Priority}, Completed: {task.IsCompleted}");
        }
        Console.WriteLine();
    }

    public void MarkComplete()
    {
        Console.Write("Enter Task ID to mark as completed: ");
        int id = int.Parse(Console.ReadLine()!);
        var task = _context.Tasks.Find(id);
        if (task is null)
        {
            Console.WriteLine("❌ Task not found.\n");
            return;
        }

        task.IsCompleted = true;
        _context.SaveChanges();
        Console.WriteLine("✅ Task marked as completed.\n");
    }

    public void DeleteTask()
    {
        Console.Write("Enter Task ID to delete: ");
        int id = int.Parse(Console.ReadLine()!);
        var task = _context.Tasks.Find(id);
        if (task is null)
        {
            Console.WriteLine("❌ Task not found.\n");
            return;
        }

        _context.Tasks.Remove(task);
        _context.SaveChanges();
        Console.WriteLine("🗑️ Task deleted.\n");
    }
}
