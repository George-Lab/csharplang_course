namespace TaskHub;

public delegate void TaskNotification(TaskItem task);

public sealed class TaskMonitor : IDisposable
{
    private readonly IRepository<TaskItem> _repository;
    private readonly TaskNotification _notify;
    private readonly TimeSpan _interval;
    private readonly CancellationTokenSource _cts = new();
    private readonly Task _worker;
    private readonly HashSet<int> _notified = new();

    public TaskMonitor(IRepository<TaskItem> repository, TaskNotification notify, TimeSpan? interval = null)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _notify = notify ?? throw new ArgumentNullException(nameof(notify));
        _interval = interval ?? TimeSpan.FromSeconds(5);
        _worker = Task.Run(LoopAsync);
    }

    private async Task LoopAsync()
    {
        while (!_cts.IsCancellationRequested)
        {
            CheckOverdue();

            try
            {
                await Task.Delay(_interval, _cts.Token);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private void CheckOverdue()
    {
        var now = DateTime.Now;
        var tasks = _repository.GetAll();

        foreach (var task in tasks)
        {
            if (task.IsOverdue(now) && _notified.Add(task.Id))
            {
                _notify(task);
            }
        }
    }

    public void Dispose()
    {
        _cts.Cancel();

        try
        {
            _worker.Wait();
        }
        catch (AggregateException)
        {
            // Task canceled.
        }
        finally
        {
            _cts.Dispose();
        }
    }
}
