using System.Collections.Concurrent;
using System.Net;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<TaskStore>();
builder.WebHost.PreferHostingUrls(false);
builder.WebHost.ConfigureKestrel(options =>
{
    // Replaces the "Kestrel" configuration section, so its Endpoints cannot open other addresses.
    options.Configure(new ConfigurationBuilder().Build());
    options.Listen(IPAddress.Loopback, builder.Configuration.GetValue("Port", 5000));
});

var app = builder.Build();

app.MapPost("/tasks", (CreateTaskRequest request, TaskStore store) =>
{
    var title = request.Title?.Trim();
    if (string.IsNullOrEmpty(title) || title.Length > 120)
    {
        return Results.BadRequest();
    }

    var task = store.Add(title);
    return Results.Created($"/tasks/{task.Id}", task);
});

app.MapGet("/tasks/{id:guid}", (Guid id, TaskStore store) =>
    store.Find(id) is { } task ? Results.Ok(task) : Results.NotFound());

app.MapPut("/tasks/{id:guid}/completed", (Guid id, CompleteTaskRequest request, TaskStore store) =>
{
    if (request.Completed is not { } completed)
    {
        return Results.BadRequest();
    }

    return store.SetCompleted(id, completed) is { } task ? Results.Ok(task) : Results.NotFound();
});

app.Run();

public sealed record CreateTaskRequest(string? Title);

public sealed record CompleteTaskRequest(bool? Completed);

public sealed record TaskItem(Guid Id, string Title, bool Completed);

public sealed class TaskStore
{
    private readonly ConcurrentDictionary<Guid, TaskItem> _tasks = new();

    public int Count => _tasks.Count;

    public TaskItem Add(string title)
    {
        var task = new TaskItem(Guid.NewGuid(), title, Completed: false);
        _tasks[task.Id] = task;
        return task;
    }

    public TaskItem? Find(Guid id) => _tasks.GetValueOrDefault(id);

    public TaskItem? SetCompleted(Guid id, bool completed)
    {
        if (Find(id) is not { } task)
        {
            return null;
        }

        var updated = task with { Completed = completed };
        _tasks[id] = updated;
        return updated;
    }
}
