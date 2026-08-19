using System.ComponentModel.DataAnnotations;
using ToDoApplication.Entities;

namespace ToDoApplication.Dtos.Tasks;

public record CreateTodoTaskRequest(
    [Required]
    [StringLength(200, MinimumLength = 1)]
    string Title,
    [StringLength(2000)]
    string? Description,
    [EnumDataType(typeof(TaskPriority))]
    TaskPriority Priority,
    DateTime? DueDate,
    int? CategoryId);
