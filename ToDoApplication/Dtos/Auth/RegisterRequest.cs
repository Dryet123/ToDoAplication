using System.ComponentModel.DataAnnotations;

namespace ToDoApplication.Dtos.Auth;

public record RegisterRequest(
    [Required]
    [StringLength(64, MinimumLength = 3)]
    string UserName,
    [Required]
    [EmailAddress]
    [StringLength(256)]
    string Email,
    [Required]
    [StringLength(128, MinimumLength = 8)]
    string Password);
