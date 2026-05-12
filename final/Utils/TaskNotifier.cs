namespace TaskHub;

public static class TaskNotifier
{
    public static void NotifyOverdue(TaskItem task)
    {
        Console.WriteLine();
        Console.WriteLine($"[OVERDUE] {task.Title} (Id: {task.Id}, Deadline: {task.Deadline:yyyy-MM-dd})");
    }
}
