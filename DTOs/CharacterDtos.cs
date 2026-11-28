using System.ComponentModel.DataAnnotations;

namespace GameApi.DTOs;

public sealed class CreateCharacterDto
{
    [Required, StringLength(50, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;

    [Required, StringLength(30, MinimumLength = 1)]
    public string Class { get; init; } = string.Empty;
}

public sealed class UpdateCharacterDto
{
    [Required, StringLength(50, MinimumLength = 2)]
    public string Name { get; init; } = string.Empty;

    [Required, StringLength(30, MinimumLength = 1)]
    public string Class { get; init; } = string.Empty;

    [Required, Range(1, 100)]
    public int? Level { get; init; }

    [Required, Range(0, 100000)]
    public int? HP { get; init; }
}

public sealed record CharacterDto(int Id, int AccountId, string Name, string Class, int Level, int HP);

public sealed record CharacterErrorDto(string Message);
