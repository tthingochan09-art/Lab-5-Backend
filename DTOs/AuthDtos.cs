using System.ComponentModel.DataAnnotations;

namespace GameApi.DTOs;

public sealed class CredentialsDto
{
    [Required, StringLength(50, MinimumLength = 3)]
    public string Username { get; init; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 6)]
    public string Password { get; init; } = string.Empty;
}

public sealed record AccountDto(int Id, string Username, DateTime? CreatedAt);

public sealed record LoginDto(string Token, string Username);
