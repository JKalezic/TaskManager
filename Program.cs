static Task? FindById(List<Task> tasks, int id)
{
    return tasks.Find(t => t.Id == id);
}

static void PrintTask(Task task)
{
    string status = task.IsCompleted ? "✓" : " ";
    Console.WriteLine($"[{status}] {task.Id}. {task.Title} [{task.Priority}]");
}

static void SeedTasks(List<Task> tasks, ref int nextId)
{
    string[] titles = { "Buy groceries", "Pay bills", "Call doctor", "Fix bug",
                        "Write tests", "Read book", "Go for a run", "Clean house",
                        "Prepare presentation", "Learn LINQ" };
    string[] priorities = { "Low", "Medium", "High" };
    Random random = new Random();

    for (int i = 0; i < 30; i++)
    {
        tasks.Add(new Task
        {
            Id = nextId,
            Title = $"{titles[i % titles.Length]} {i + 1}",
            Priority = priorities[random.Next(priorities.Length)]
        });
        nextId++;
    }
    Console.WriteLine("✓ 30 tasks seeded.");
}



List<Task> tasks = new();
int nextId = 1;

Console.WriteLine("=== Task Manager ===");
Console.WriteLine("Commands: add, list, complete, delete, search, quit");
Console.WriteLine();

while (true)
{
    Console.Write("> ");
    string? input = Console.ReadLine();

    if (input == "quit")
    {
        Console.WriteLine("Goodbye!");
        break;
    }
    else if (input == "add")
    {

        Console.Write("Title: ");
        string? title = Console.ReadLine();

        Console.Write("Priority (Low, Medium, High): ");
        string? priority = Console.ReadLine();

        if (priority != "Low" && priority != "Medium" && priority != "High")
        {
            priority = "Medium";
            Console.WriteLine("Invalid priority, defaulting to Medium.");
        }

        Task task = new Task
        {
            Id = nextId,
            Title = title ?? "No title",
            Priority = priority
        };

        tasks.Add(task);
        nextId++;
        Console.WriteLine($"✓ Task {task.Id} added: {task.Title} [{task.Priority}]");

    }
    else if (input == "list")
    {
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks yet.");
        }

        else
        {
            foreach (Task task in tasks)
            {
                PrintTask(task);
            }
        }

    }
    else if (input == "complete")
    {
        Console.Write("Task ID to complete: ");
        string? idInput = Console.ReadLine();

        if (int.TryParse(idInput, out int id))
        {
            Task? found = FindById(tasks, id);

            if (found != null)
            {
                found.IsCompleted = true;
                Console.WriteLine($"✓ Task {found.Id} marked as complete.");
            }
            else
            {
                Console.WriteLine($"No task found with ID {id}.");
            }
        }

        else
        {
            Console.WriteLine("Invalid ID. Please enter a number.");
        }
    }
    else if (input == "delete")
    {
        Console.Write("Task ID to delete: ");
        string? idInput = Console.ReadLine();

        if (int.TryParse(idInput, out int id))
        {
            Task? found = FindById(tasks, id);

            if (found != null)
            {
                tasks.Remove(found);
                Console.WriteLine($"✓ Task {id} deleted.");
            }
            else
            {
                Console.WriteLine($"No task found with ID {id}.");
            }
        }
        else
        {
            Console.WriteLine("Invalid ID. Please enter a number.");
        }
    }
    else if (input == "search")
    {
        Console.Write("Search: ");
        string? keyword = Console.ReadLine();

        List<Task> results = tasks.FindAll(t =>
            t.Title.Contains(keyword ?? "", StringComparison.OrdinalIgnoreCase));

        if (results.Count == 0)
        {
            Console.WriteLine("No tasks found.");
        }
        else
        {
            foreach (Task task in results)
            {
                PrintTask(task);
            }
        }
    }
    else if (input == "seed")
    {
        SeedTasks(tasks, ref nextId);
    }
    else
    {
        Console.WriteLine("Unknown command. Try: add, list, complete, delete, search, quit");
    }
}

class Task
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool IsCompleted { get; set; } = false;
    public string Priority { get; set; } = "Medium";
}

