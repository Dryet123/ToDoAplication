namespace ToDoApplication.Entities;

public class TodoTask : IEntity
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsCompleted { get; set; }

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public DateTime CreatedAt { get; set; }

    public DateTime? DueDate { get; set; }

    public DateTime? CompletedAt { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public int? CategoryId { get; set; }

    public Category? Category { get; set; }
}
