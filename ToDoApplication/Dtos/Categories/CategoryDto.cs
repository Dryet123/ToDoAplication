namespace ToDoApplication.Dtos.Categories;

public record CategoryDto(int Id, string Name, string? Description, string? Color, DateTime CreatedAt);
