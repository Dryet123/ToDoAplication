namespace ToDoApplication.Entities;

public class User : IEntity
{
    public int Id { get; set; }

    public string UserName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public ICollection<Category> Categories { get; set; } = new List<Category>();

    public ICollection<TodoTask> Tasks { get; set; } = new List<TodoTask>();
}
