namespace TaskManager.Shared.Models
{
    public enum TaskStatus
    {
        ToDo = 0,
        InProgress = 1,
        Done = 2,
        Blocked = 3
    }

    public enum TaskPriority
    {
        Low = 0,
        Medium = 1,
        High = 2,
        Critical = 3
    }
}
