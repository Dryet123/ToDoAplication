using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using ToDoApplication.Dtos.Auth;
using ToDoApplication.Exceptions;
using ToDoApplication.Interfaces.Services;

namespace ToDoApplication.Controllers;

[Route("api/auth")]
public class AuthController : ApiControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _authService.RegisterAsync(request, cancellationToken));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _authService.LoginAsync(request, cancellationToken));
    }

    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var tokenId = User.FindFirstValue(JwtRegisteredClaimNames.Jti);

        if (string.IsNullOrEmpty(tokenId))
        {
            throw new AuthenticationFailedException("Token does not contain an identifier.");
        }

        await _authService.LogoutAsync(tokenId, GetTokenExpiration(), cancellationToken);

        return NoContent();
    }

    private DateTime GetTokenExpiration()
    {
        var value = User.FindFirstValue(JwtRegisteredClaimNames.Exp);

        if (!long.TryParse(value, out var secondsSinceEpoch))
        {
            throw new AuthenticationFailedException("Token does not contain a valid expiration.");
        }

        return DateTimeOffset.FromUnixTimeSeconds(secondsSinceEpoch).UtcDateTime;
    }
}
