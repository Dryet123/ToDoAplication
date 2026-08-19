using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using ToDoApplication.Exceptions;

namespace ToDoApplication.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    protected int CurrentUserId
    {
        get
        {
            var value = User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (!int.TryParse(value, out var userId))
            {
                throw new AuthenticationFailedException("Token does not contain a valid user identifier.");
            }

            return userId;
        }
    }
}
