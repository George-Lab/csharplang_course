using System.Text.Json;

namespace TaskHub;

public sealed class TaskFileService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public async Task SaveAsync(string path, IReadOnlyCollection<TaskItem> tasks, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Path is required.", nameof(path));
        }

        var json = JsonSerializer.Serialize(tasks, JsonOptions);
        await File.WriteAllTextAsync(path, json, cancellationToken);
    }

    public async Task<List<TaskItem>> LoadAsync(string path, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Path is required.", nameof(path));
        }

        if (!File.Exists(path))
        {
            return new List<TaskItem>();
        }

        var json = await File.ReadAllTextAsync(path, cancellationToken);
        var tasks = JsonSerializer.Deserialize<List<TaskItem>>(json, JsonOptions);
        return tasks ?? new List<TaskItem>();
    }
}
