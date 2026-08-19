using ToDoApplication.Dtos.Auth;
using ToDoApplication.Entities;

namespace ToDoApplication.Interfaces.Services;

public interface IJwtTokenService
{
    AccessToken CreateToken(User user);
}
