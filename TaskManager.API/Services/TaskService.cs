using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TaskManager.API.Data;
using TaskManager.API.DTOs;
using TaskManager.API.Models;
using TaskManager.Shared.Models;
using TaskStatus = TaskManager.Shared.Models.TaskStatus;


namespace TaskManager.API.Services;

public interface ITaskService
{
    Task<IEnumerable<TaskResponseDto>> GetAllTasksAsync(TaskStatus? status, TaskPriority? priority);
    Task<TaskResponseDto?> GetTaskByIdAsync(int id);
    Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto dto);
    Task<TaskResponseDto?> UpdateTaskAsync(int id, UpdateTaskDto dto);
    Task<bool> SoftDeleteTaskAsync(int id);
    Task<IEnumerable<TaskSummaryDto>> GetSummaryAsync();
}

public class TaskService : ITaskService
{
    private readonly TaskDbContext _context;
    private readonly string _connectionString;

    public TaskService(TaskDbContext context, IConfiguration configuration)
    {
        _context = context;
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    public async Task<IEnumerable<TaskResponseDto>> GetAllTasksAsync(TaskStatus? status, TaskPriority? priority)
    {
        // LINQ query demonstrating filtering and sorting
        var query = _context.Tasks.AsQueryable();

        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        if (priority.HasValue)
            query = query.Where(t => t.Priority == priority.Value);

        var tasks = await query
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.CreatedDate)
            .Select(t => MapToDto(t))
            .ToListAsync();

        return tasks;
    }

    public async Task<TaskResponseDto?> GetTaskByIdAsync(int id)
    {
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        return task == null ? null : MapToDto(task);
    }

    public async Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto dto)
    {
        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            Status = dto.Status,
            Priority = dto.Priority,
            AssignedTo = dto.AssignedTo,
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
        return MapToDto(task);
    }

    public async Task<TaskResponseDto?> UpdateTaskAsync(int id, UpdateTaskDto dto)
    {
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        if (task == null) return null;

        task.Title = dto.Title;
        task.Description = dto.Description;
        task.Status = dto.Status;
        task.Priority = dto.Priority;
        task.AssignedTo = dto.AssignedTo;
        task.ModifiedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return MapToDto(task);
    }

    public async Task<bool> SoftDeleteTaskAsync(int id)
    {
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        if (task == null) return false;

        task.IsDeleted = true;
        task.ModifiedDate = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<TaskSummaryDto>> GetSummaryAsync()
    {
        // Raw SQL query (not EF) returning count grouped by status and priority
        var results = new List<TaskSummaryDto>();
        var sql = @"
            SELECT 
                CASE Status
                    WHEN 0 THEN 'To Do'
                    WHEN 1 THEN 'In Progress'
                    WHEN 2 THEN 'Done'
                    WHEN 3 THEN 'Blocked'
                    ELSE 'Unknown'
                END AS Status,
                CASE Priority
                    WHEN 0 THEN 'Low'
                    WHEN 1 THEN 'Medium'
                    WHEN 2 THEN 'High'
                    WHEN 3 THEN 'Critical'
                    ELSE 'Unknown'
                END AS Priority,
                COUNT(*) AS Count
            FROM Tasks
            WHERE IsDeleted = 0
            GROUP BY Status, Priority
            ORDER BY Status, Priority;";

        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand(sql, conn);
        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            results.Add(new TaskSummaryDto
            {
                Status = reader.GetString(0),
                Priority = reader.GetString(1),
                Count = reader.GetInt32(2)
            });
        }

        return results;
    }

    private static TaskResponseDto MapToDto(TaskItem task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        Status = task.Status.ToString(),
        Priority = task.Priority.ToString(),
        StatusValue = (int)task.Status,
        PriorityValue = (int)task.Priority,
        AssignedTo = task.AssignedTo,
        CreatedDate = task.CreatedDate,
        ModifiedDate = task.ModifiedDate
    };
}
