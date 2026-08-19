using System.ComponentModel.DataAnnotations;

namespace ToDoApplication.Dtos.Categories;

public record UpdateCategoryRequest(
    [Required]
    [StringLength(100, MinimumLength = 1)]
    string Name,
    [StringLength(500)]
    string? Description,
    [StringLength(16)]
    string? Color);
