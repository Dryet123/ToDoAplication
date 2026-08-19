using System.ComponentModel.DataAnnotations;

namespace ToDoApplication.Dtos.Users;

public record UpdateUserRequest(
    [Required]
    [StringLength(64, MinimumLength = 3)]
    string UserName,
    [Required]
    [EmailAddress]
    [StringLength(256)]
    string Email);
