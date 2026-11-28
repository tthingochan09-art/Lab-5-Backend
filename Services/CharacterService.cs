using GameApi.Data;
using GameApi.DTOs;
using GameApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GameApi.Services;

public sealed class CharacterService(GameDbContext db)
{
    public Task<List<CharacterDto>> GetMine(int accountId, CancellationToken cancellationToken) =>
        db.Characters.AsNoTracking()
            .Where(character => character.AccountId == accountId)
            .OrderBy(character => character.Id)
            .Select(character => new CharacterDto(character.Id, character.AccountId,
                character.Name, character.Class, character.Level, character.HP, character.CreatedAt))
            .ToListAsync(cancellationToken);

    public async Task<bool> Delete(int accountId, int characterId, CancellationToken cancellationToken)
    {
        var affectedRows = await db.Characters
            .Where(character => character.Id == characterId && character.AccountId == accountId)
            .ExecuteDeleteAsync(cancellationToken);
        return affectedRows == 1;
    }

    public async Task<CharacterDto> CreateAsync(int accountId, CreateCharacterDto request,
        CancellationToken cancellationToken)
    {
        var character = new Character { AccountId = accountId, Name = request.Name, Class = request.Class };
        db.Characters.Add(character);
        await db.SaveChangesAsync(cancellationToken);
        return ToDto(character);
    }

    public async Task<CharacterDto?> UpdateAsync(int accountId, int characterId, UpdateCharacterDto request,
        CancellationToken cancellationToken)
    {
        var character = await db.Characters.SingleOrDefaultAsync(
            character => character.Id == characterId && character.AccountId == accountId, cancellationToken);
        if (character is null)
            return null;

        character.Name = request.Name;
        character.Class = request.Class;
        character.Level = request.Level!.Value;
        character.HP = request.HP!.Value;
        await db.SaveChangesAsync(cancellationToken);
        return ToDto(character);
    }

    private static CharacterDto ToDto(Character character) => new(
        character.Id, character.AccountId, character.Name, character.Class, character.Level, character.HP, character.CreatedAt);
}
