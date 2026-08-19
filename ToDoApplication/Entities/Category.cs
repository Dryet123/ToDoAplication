namespace ToDoApplication.Entities;

public class Category : IEntity
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? Color { get; set; }

    public DateTime CreatedAt { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public ICollection<TodoTask> Tasks { get; set; } = new List<TodoTask>();
}
