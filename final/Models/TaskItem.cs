namespace TaskHub;

public sealed class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public PriorityLevel Priority { get; set; }
    public DateTime Deadline { get; set; }
    public TaskStatus Status { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public bool IsOverdue(DateTime now)
    {
        return Status != TaskStatus.Done && Deadline < now;
    }
}
