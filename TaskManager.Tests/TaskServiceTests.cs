using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TaskManager.API.Data;
using TaskManager.API.DTOs;
using TaskManager.API.Models;
using TaskManager.API.Services;
using Xunit;
using SharedTaskStatus = TaskManager.Shared.Models.TaskStatus;
using SharedTaskPriority = TaskManager.Shared.Models.TaskPriority;

namespace TaskManager.Tests;

public class TaskServiceTests : IDisposable
{
    private readonly TaskDbContext _context;
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        var options = new DbContextOptionsBuilder<TaskDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new TaskDbContext(options);

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Server=test;Database=test;"
            })
            .Build();

        _service = new TaskService(_context, config);
    }

    public void Dispose() => _context.Dispose();

    private async Task<TaskItem> SeedTask(
        string title = "Test Task",
        SharedTaskStatus status = SharedTaskStatus.ToDo,
        SharedTaskPriority priority = SharedTaskPriority.Medium,
        string? assignedTo = "Alice",
        bool isDeleted = false)
    {
        var task = new TaskItem
        {
            Title = title,
            Description = "A description",
            Status = status,
            Priority = priority,
            AssignedTo = assignedTo,
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow,
            IsDeleted = isDeleted
        };
        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
        return task;
    }

    [Fact]
    public async Task GetAllTasksAsync_ReturnsAllNonDeletedTasks()
    {
        await SeedTask("Task 1");
        await SeedTask("Task 2");
        await SeedTask("Deleted Task", isDeleted: true);

        var result = await _service.GetAllTasksAsync(null, null);

        result.Should().HaveCount(2);
        result.Should().NotContain(t => t.Title == "Deleted Task");
    }

    [Fact]
    public async Task GetAllTasksAsync_FiltersByStatus()
    {
        await SeedTask("ToDo Task", status: SharedTaskStatus.ToDo);
        await SeedTask("Done Task", status: SharedTaskStatus.Done);
        await SeedTask("InProgress Task", status: SharedTaskStatus.InProgress);

        var result = await _service.GetAllTasksAsync(SharedTaskStatus.ToDo, null);

        result.Should().HaveCount(1);
        result.First().Status.Should().Be("ToDo");
    }

    [Fact]
    public async Task GetAllTasksAsync_FiltersByPriority()
    {
        await SeedTask("High Task", priority: SharedTaskPriority.High);
        await SeedTask("Low Task", priority: SharedTaskPriority.Low);
        await SeedTask("Critical Task", priority: SharedTaskPriority.Critical);

        var result = await _service.GetAllTasksAsync(null, SharedTaskPriority.High);

        result.Should().HaveCount(1);
        result.First().Priority.Should().Be("High");
    }

    [Fact]
    public async Task GetAllTasksAsync_FiltersByStatusAndPriority()
    {
        await SeedTask("Match", status: SharedTaskStatus.InProgress, priority: SharedTaskPriority.Critical);
        await SeedTask("Wrong Priority", status: SharedTaskStatus.InProgress, priority: SharedTaskPriority.Low);
        await SeedTask("Wrong Status", status: SharedTaskStatus.Done, priority: SharedTaskPriority.Critical);

        var result = await _service.GetAllTasksAsync(SharedTaskStatus.InProgress, SharedTaskPriority.Critical);

        result.Should().HaveCount(1);
        result.First().Title.Should().Be("Match");
    }

    [Fact]
    public async Task GetAllTasksAsync_ReturnsSortedByPriorityDescending()
    {
        await SeedTask("Low", priority: SharedTaskPriority.Low);
        await SeedTask("Critical", priority: SharedTaskPriority.Critical);
        await SeedTask("Medium", priority: SharedTaskPriority.Medium);

        var result = (await _service.GetAllTasksAsync(null, null)).ToList();

        result[0].Priority.Should().Be("Critical");
        result[1].Priority.Should().Be("Medium");
        result[2].Priority.Should().Be("Low");
    }

    [Fact]
    public async Task GetAllTasksAsync_ReturnsEmpty_WhenNoTasks()
    {
        var result = await _service.GetAllTasksAsync(null, null);
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetTaskByIdAsync_ReturnsTask_WhenExists()
    {
        var seeded = await SeedTask("Find Me");

        var result = await _service.GetTaskByIdAsync(seeded.Id);

        result.Should().NotBeNull();
        result!.Title.Should().Be("Find Me");
        result.Id.Should().Be(seeded.Id);
    }

    [Fact]
    public async Task GetTaskByIdAsync_ReturnsNull_WhenNotFound()
    {
        var result = await _service.GetTaskByIdAsync(9999);
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetTaskByIdAsync_ReturnsNull_WhenSoftDeleted()
    {
        var seeded = await SeedTask("Deleted", isDeleted: true);

        var result = await _service.GetTaskByIdAsync(seeded.Id);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateTaskAsync_CreatesAndReturnsTask()
    {
        var dto = new CreateTaskDto
        {
            Title = "New Task",
            Description = "Details here",
            Status = SharedTaskStatus.ToDo,
            Priority = SharedTaskPriority.High,
            AssignedTo = "Bob"
        };

        var result = await _service.CreateTaskAsync(dto);

        result.Should().NotBeNull();
        result.Title.Should().Be("New Task");
        result.Priority.Should().Be("High");
        result.AssignedTo.Should().Be("Bob");
        result.Id.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task CreateTaskAsync_PersistsToDatabase()
    {
        var dto = new CreateTaskDto { Title = "Persisted Task", Status = SharedTaskStatus.ToDo, Priority = SharedTaskPriority.Low };

        var result = await _service.CreateTaskAsync(dto);

        var inDb = await _context.Tasks.FindAsync(result.Id);
        inDb.Should().NotBeNull();
        inDb!.Title.Should().Be("Persisted Task");
    }

    [Fact]
    public async Task CreateTaskAsync_SetsCreatedAndModifiedDate()
    {
        var before = DateTime.UtcNow.AddSeconds(-1);
        var dto = new CreateTaskDto { Title = "Timed Task", Status = SharedTaskStatus.ToDo, Priority = SharedTaskPriority.Low };

        var result = await _service.CreateTaskAsync(dto);

        result.CreatedDate.Should().BeAfter(before);
        result.ModifiedDate.Should().BeAfter(before);
    }

    [Fact]
    public async Task UpdateTaskAsync_UpdatesAndReturnsTask()
    {
        var seeded = await SeedTask("Original Title");
        var dto = new UpdateTaskDto
        {
            Title = "Updated Title",
            Status = SharedTaskStatus.Done,
            Priority = SharedTaskPriority.Critical,
            AssignedTo = "Carol"
        };

        var result = await _service.UpdateTaskAsync(seeded.Id, dto);

        result.Should().NotBeNull();
        result!.Title.Should().Be("Updated Title");
        result.Status.Should().Be("Done");
        result.Priority.Should().Be("Critical");
        result.AssignedTo.Should().Be("Carol");
    }

    [Fact]
    public async Task UpdateTaskAsync_ReturnsNull_WhenNotFound()
    {
        var dto = new UpdateTaskDto { Title = "X", Status = SharedTaskStatus.ToDo, Priority = SharedTaskPriority.Low };

        var result = await _service.UpdateTaskAsync(9999, dto);

        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateTaskAsync_UpdatesModifiedDate()
    {
        var seeded = await SeedTask();
        var originalModified = seeded.ModifiedDate;
        await Task.Delay(10);

        var dto = new UpdateTaskDto { Title = "Updated", Status = SharedTaskStatus.InProgress, Priority = SharedTaskPriority.High };
        var result = await _service.UpdateTaskAsync(seeded.Id, dto);

        result!.ModifiedDate.Should().BeAfter(originalModified);
    }

    [Fact]
    public async Task SoftDeleteTaskAsync_ReturnsTrue_WhenTaskExists()
    {
        var seeded = await SeedTask();

        var result = await _service.SoftDeleteTaskAsync(seeded.Id);

        result.Should().BeTrue();
    }

    [Fact]
    public async Task SoftDeleteTaskAsync_SetsIsDeletedTrue()
    {
        var seeded = await SeedTask();

        await _service.SoftDeleteTaskAsync(seeded.Id);

        var inDb = await _context.Tasks.IgnoreQueryFilters().FirstOrDefaultAsync(t => t.Id == seeded.Id);
        inDb!.IsDeleted.Should().BeTrue();
    }

    [Fact]
    public async Task SoftDeleteTaskAsync_DoesNotRemoveFromDatabase()
    {
        var seeded = await SeedTask();

        await _service.SoftDeleteTaskAsync(seeded.Id);

        var inDb = await _context.Tasks.IgnoreQueryFilters().FirstOrDefaultAsync(t => t.Id == seeded.Id);
        inDb.Should().NotBeNull();
    }

    [Fact]
    public async Task SoftDeleteTaskAsync_ReturnsFalse_WhenNotFound()
    {
        var result = await _service.SoftDeleteTaskAsync(9999);
        result.Should().BeFalse();
    }

    [Fact]
    public async Task SoftDeleteTaskAsync_MakesTaskInvisibleToNormalQueries()
    {
        var seeded = await SeedTask("To Delete");

        await _service.SoftDeleteTaskAsync(seeded.Id);

        var result = await _service.GetTaskByIdAsync(seeded.Id);
        result.Should().BeNull();
    }
}