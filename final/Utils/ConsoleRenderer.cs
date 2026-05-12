namespace TaskHub;

public static class ConsoleRenderer
{
    public static void PrintTasks(IEnumerable<TaskItem> tasks)
    {
        var list = tasks.ToList();
        if (list.Count == 0)
        {
            Console.WriteLine("No tasks found.");
            return;
        }

        foreach (var task in list)
        {
            PrintTask(task);
        }
    }

    public static void PrintTask(TaskItem task)
    {
        Console.WriteLine($"[{task.Id}] {task.Title}");
        Console.WriteLine($"  Desc: {task.Description}");
        Console.WriteLine($"  Priority: {task.Priority} | Status: {task.Status} | Deadline: {task.Deadline:yyyy-MM-dd}");
    }
}
