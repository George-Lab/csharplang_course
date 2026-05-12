namespace TaskHub;

public static class Program
{
    private const string DefaultFilePath = "tasks.json";

    public static async Task Main()
    {
        var repository = new TaskRepository();
        var fileService = new TaskFileService();
        var statsService = new TaskStatisticsService();

        using var monitor = new TaskMonitor(repository, TaskNotifier.NotifyOverdue);

        var exit = false;
        while (!exit)
        {
            PrintMenu();
            var choice = InputHelper.ReadInt("Select option: ", 1, 9);
            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    CreateTask(repository);
                    break;
                case 2:
                    ViewTasks(repository);
                    break;
                case 3:
                    EditTask(repository);
                    break;
                case 4:
                    DeleteTask(repository);
                    break;
                case 5:
                    SearchTasks(repository);
                    break;
                case 6:
                    ShowStatistics(repository, statsService);
                    break;
                case 7:
                    await SaveAsync(fileService, repository);
                    break;
                case 8:
                    await LoadAsync(fileService, repository);
                    break;
                case 9:
                    exit = true;
                    break;
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("TaskHub");
        Console.WriteLine("1. Create task");
        Console.WriteLine("2. View tasks");
        Console.WriteLine("3. Edit task");
        Console.WriteLine("4. Delete task");
        Console.WriteLine("5. Search tasks");
        Console.WriteLine("6. Statistics");
        Console.WriteLine("7. Save to file");
        Console.WriteLine("8. Load from file");
        Console.WriteLine("9. Exit");
    }

    private static void CreateTask(TaskRepository repository)
    {
        var title = InputHelper.ReadRequired("Title: ");
        var description = InputHelper.ReadRequired("Description: ");
        var priority = InputHelper.ReadEnum<PriorityLevel>("Priority:");
        var deadline = InputHelper.ReadDate("Deadline (yyyy-mm-dd): ");
        var status = InputHelper.ReadEnum<TaskStatus>("Status:");

        var task = new TaskItem
        {
            Title = title,
            Description = description,
            Priority = priority,
            Deadline = deadline,
            Status = status
        };

        repository.Add(task);
        Console.WriteLine($"Task created with Id {task.Id}.");
    }

    private static void ViewTasks(TaskRepository repository)
    {
        Console.WriteLine("1. All");
        Console.WriteLine("2. Done");
        Console.WriteLine("3. Not done");
        Console.WriteLine("4. High priority");

        var choice = InputHelper.ReadInt("Select view: ", 1, 4);
        IReadOnlyList<TaskItem> tasks = choice switch
        {
            1 => repository.GetAll(),
            2 => repository.Find(t => t.Status == TaskStatus.Done),
            3 => repository.Find(t => t.Status != TaskStatus.Done),
            4 => repository.Find(t => t.Priority == PriorityLevel.High),
            _ => repository.GetAll()
        };

        ConsoleRenderer.PrintTasks(tasks);
    }

    private static void EditTask(TaskRepository repository)
    {
        var id = InputHelper.ReadInt("Task Id: ", 1, int.MaxValue);
        var existing = repository.GetById(id);
        if (existing is null)
        {
            Console.WriteLine("Task not found.");
            return;
        }

        var title = InputHelper.ReadOptional($"Title ({existing.Title}): ");
        var description = InputHelper.ReadOptional($"Description ({existing.Description}): ");
        var priority = InputHelper.ReadOptionalEnum<PriorityLevel>($"Priority ({existing.Priority}):");
        var status = InputHelper.ReadOptionalEnum<TaskStatus>($"Status ({existing.Status}):");

        var updated = new TaskItem
        {
            Id = existing.Id,
            Title = title ?? existing.Title,
            Description = description ?? existing.Description,
            Priority = priority ?? existing.Priority,
            Status = status ?? existing.Status,
            Deadline = existing.Deadline,
            CreatedAt = existing.CreatedAt
        };

        repository.Update(updated);
        Console.WriteLine("Task updated.");
    }

    private static void DeleteTask(TaskRepository repository)
    {
        var id = InputHelper.ReadInt("Task Id: ", 1, int.MaxValue);
        if (repository.Remove(id))
        {
            Console.WriteLine("Task deleted.");
        }
        else
        {
            Console.WriteLine("Task not found.");
        }
    }

    private static void SearchTasks(TaskRepository repository)
    {
        Console.WriteLine("1. By title");
        Console.WriteLine("2. By status");
        Console.WriteLine("3. By priority");

        var choice = InputHelper.ReadInt("Select search: ", 1, 3);
        List<TaskItem> results = choice switch
        {
            1 => SearchByTitle(repository),
            2 => SearchByStatus(repository),
            3 => SearchByPriority(repository),
            _ => new List<TaskItem>()
        };

        ConsoleRenderer.PrintTasks(results);
    }

    private static List<TaskItem> SearchByTitle(TaskRepository repository)
    {
        var term = InputHelper.ReadRequired("Title contains: ");
        return repository.Find(t => t.Title.Contains(term, StringComparison.OrdinalIgnoreCase));
    }

    private static List<TaskItem> SearchByStatus(TaskRepository repository)
    {
        var status = InputHelper.ReadEnum<TaskStatus>("Status:");
        return repository.Find(t => t.Status == status);
    }

    private static List<TaskItem> SearchByPriority(TaskRepository repository)
    {
        var priority = InputHelper.ReadEnum<PriorityLevel>("Priority:");
        return repository.Find(t => t.Priority == priority);
    }

    private static void ShowStatistics(TaskRepository repository, TaskStatisticsService statsService)
    {
        var stats = statsService.BuildStats(repository.GetAll(), DateTime.Now);

        Console.WriteLine($"Total: {stats.Total}");
        Console.WriteLine($"Done: {stats.Done}");
        Console.WriteLine($"Overdue: {stats.Overdue}");
        Console.WriteLine("By priority:");

        foreach (var entry in stats.ByPriority)
        {
            Console.WriteLine($"  {entry.Key}: {entry.Value}");
        }
    }

    private static async Task SaveAsync(TaskFileService fileService, TaskRepository repository)
    {
        var path = InputHelper.ReadOptional($"File path (default {DefaultFilePath}): ") ?? DefaultFilePath;

        try
        {
            await fileService.SaveAsync(path, repository.GetAll());
            Console.WriteLine($"Saved to {path}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Save failed: {ex.Message}");
        }
    }

    private static async Task LoadAsync(TaskFileService fileService, TaskRepository repository)
    {
        var path = InputHelper.ReadOptional($"File path (default {DefaultFilePath}): ") ?? DefaultFilePath;

        try
        {
            var tasks = await fileService.LoadAsync(path);
            repository.ReplaceAll(tasks);
            Console.WriteLine($"Loaded {tasks.Count} tasks.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Load failed: {ex.Message}");
        }
    }
}
