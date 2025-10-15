using CodeFirstConsole;

TaskService service = new();

while (true)
{
    Console.WriteLine("=== Task Tracker ===");
    Console.WriteLine("1. Add Task");
    Console.WriteLine("2. View All Tasks");
    Console.WriteLine("3. View Pending Tasks");
    Console.WriteLine("4. Mark Task as Completed");
    Console.WriteLine("5. Delete Task");
    Console.WriteLine("0. Exit");
    Console.Write("Select: ");

    string? choice = Console.ReadLine();
    Console.WriteLine();

    switch (choice)
    {
        case "1": service.AddTask(); break;
        case "2": service.ListTasks(); break;
        case "3": service.ListTasks(onlyPending: true); break;
        case "4": service.MarkComplete(); break;
        case "5": service.DeleteTask(); break;
        case "0": return;
        default: Console.WriteLine("Invalid choice.\n"); break;
    }
}
