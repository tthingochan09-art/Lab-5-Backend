using GameApi.DTOs;
using GameApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameApi.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(AuthService auth) : ControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType(typeof(AccountDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AccountDto>> Register(CredentialsDto request, CancellationToken cancellationToken)
    {
        var account = await auth.RegisterAsync(request, cancellationToken);
        return account is null
            ? Conflict(new ProblemDetails { Title = "Username already exists.", Status = 409 })
            : StatusCode(StatusCodes.Status201Created, account);
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorDto), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginDto>> Login(CredentialsDto request, CancellationToken cancellationToken)
    {
        var login = await auth.LoginAsync(request, cancellationToken);
        return login is null ? Unauthorized(new ApiErrorDto("Tên tài khoản hoặc mật khẩu không đúng")) : Ok(login);
    }
}
