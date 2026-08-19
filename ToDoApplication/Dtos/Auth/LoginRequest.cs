using System.ComponentModel.DataAnnotations;

namespace ToDoApplication.Dtos.Auth;

public record LoginRequest(
    [Required]
    [EmailAddress]
    string Email,
    [Required]
    string Password);
