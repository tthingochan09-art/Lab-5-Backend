using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using GameApi.DTOs;
using GameApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GameApi.Controllers;

[ApiController]
[Authorize]
[Route("api/characters")]
public sealed class CharactersController(CharacterService characters) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<CharacterDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorDto), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<CharacterDto>>> GetMine(CancellationToken cancellationToken)
    {
        if (!TryGetAccountId(out var accountId))
            return Unauthorized(new ApiErrorDto("Token không hợp lệ hoặc đã hết hạn"));

        return Ok(await characters.GetMine(accountId, cancellationToken));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiErrorDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiErrorDto), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        if (!TryGetAccountId(out var accountId))
            return Unauthorized(new ApiErrorDto("Token không hợp lệ hoặc đã hết hạn"));

        var deleted = await characters.Delete(accountId, id, cancellationToken);
        return deleted ? NoContent() : NotFound(new ApiErrorDto("Không tìm thấy nhân vật của bạn"));
    }

    [HttpPost]
    [ProducesResponseType(typeof(CharacterDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorDto), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<CharacterDto>> Create(CreateCharacterDto request, CancellationToken cancellationToken)
    {
        if (!TryGetAccountId(out var accountId))
            return Unauthorized(new ApiErrorDto("Token không hợp lệ hoặc đã hết hạn"));

        var character = await characters.CreateAsync(accountId, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, character);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(CharacterDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiErrorDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CharacterDto>> Update(int id, UpdateCharacterDto request,
        CancellationToken cancellationToken)
    {
        if (!TryGetAccountId(out var accountId))
            return Unauthorized(new ApiErrorDto("Token không hợp lệ hoặc đã hết hạn"));

        var character = await characters.UpdateAsync(accountId, id, request, cancellationToken);
        return character is null ? NotFound(new ApiErrorDto("Không tìm thấy nhân vật của bạn")) : Ok(character);
    }

    private bool TryGetAccountId(out int accountId) =>
        int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out accountId) && accountId > 0;
}
