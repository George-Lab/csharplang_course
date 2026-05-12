namespace TaskHub;

public delegate bool TaskFilter(TaskItem task);

public sealed class TaskRepository : IRepository<TaskItem>
{
    private readonly List<TaskItem> _tasks = new();
    private readonly object _sync = new();
    private int _nextId = 1;

    public void Add(TaskItem item)
    {
        if (item is null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        lock (_sync)
        {
            item.Id = _nextId++;
            _tasks.Add(item);
        }
    }

    public bool Update(TaskItem item)
    {
        if (item is null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        lock (_sync)
        {
            var existing = _tasks.FirstOrDefault(t => t.Id == item.Id);
            if (existing is null)
            {
                return false;
            }

            existing.Title = item.Title;
            existing.Description = item.Description;
            existing.Priority = item.Priority;
            existing.Status = item.Status;
            existing.Deadline = item.Deadline;
            return true;
        }
    }

    public bool Remove(int id)
    {
        lock (_sync)
        {
            var index = _tasks.FindIndex(t => t.Id == id);
            if (index < 0)
            {
                return false;
            }

            _tasks.RemoveAt(index);
            return true;
        }
    }

    public IReadOnlyList<TaskItem> GetAll()
    {
        lock (_sync)
        {
            return _tasks.ToList();
        }
    }

    public TaskItem? GetById(int id)
    {
        lock (_sync)
        {
            return _tasks.FirstOrDefault(t => t.Id == id);
        }
    }

    public List<TaskItem> Find(TaskFilter filter)
    {
        if (filter is null)
        {
            throw new ArgumentNullException(nameof(filter));
        }

        lock (_sync)
        {
            return _tasks.Where(t => filter(t)).ToList();
        }
    }

    public void ReplaceAll(IEnumerable<TaskItem> items)
    {
        if (items is null)
        {
            throw new ArgumentNullException(nameof(items));
        }

        lock (_sync)
        {
            _tasks.Clear();
            _tasks.AddRange(items);
            _nextId = _tasks.Count == 0 ? 1 : _tasks.Max(t => t.Id) + 1;
        }
    }
}
