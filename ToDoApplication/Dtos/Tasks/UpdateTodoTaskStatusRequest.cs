using System.ComponentModel.DataAnnotations;

namespace ToDoApplication.Dtos.Tasks;

public record UpdateTodoTaskStatusRequest([Required] bool? IsCompleted);
