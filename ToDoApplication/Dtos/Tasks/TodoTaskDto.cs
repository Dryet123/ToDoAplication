using ToDoApplication.Entities;

namespace ToDoApplication.Dtos.Tasks;

public record TodoTaskDto(
    int Id,
    string Title,
    string? Description,
    bool IsCompleted,
    TaskPriority Priority,
    DateTime CreatedAt,
    DateTime? DueDate,
    DateTime? CompletedAt,
    int? CategoryId,
    string? CategoryName);
