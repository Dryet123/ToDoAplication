using System.ComponentModel.DataAnnotations;

namespace ToDoApplication.Dtos.Users;

public record ChangePasswordRequest(
    [Required]
    string CurrentPassword,
    [Required]
    [StringLength(128, MinimumLength = 8)]
    string NewPassword);
