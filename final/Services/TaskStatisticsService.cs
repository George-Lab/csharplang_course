namespace TaskHub;

public sealed class TaskStatisticsService
{
    public TaskStats BuildStats(IReadOnlyCollection<TaskItem> tasks, DateTime now)
    {
        var total = tasks.Count;
        var done = tasks.Count(t => t.Status == TaskStatus.Done);
        var overdue = tasks.Count(t => t.IsOverdue(now));

        var byPriority = new Dictionary<PriorityLevel, int>
        {
            [PriorityLevel.Low] = tasks.Count(t => t.Priority == PriorityLevel.Low),
            [PriorityLevel.Medium] = tasks.Count(t => t.Priority == PriorityLevel.Medium),
            [PriorityLevel.High] = tasks.Count(t => t.Priority == PriorityLevel.High)
        };

        return new TaskStats(total, done, overdue, byPriority);
    }
}

public sealed class TaskStats
{
    public TaskStats(int total, int done, int overdue, IReadOnlyDictionary<PriorityLevel, int> byPriority)
    {
        Total = total;
        Done = done;
        Overdue = overdue;
        ByPriority = byPriority;
    }

    public int Total { get; }
    public int Done { get; }
    public int Overdue { get; }
    public IReadOnlyDictionary<PriorityLevel, int> ByPriority { get; }
}
