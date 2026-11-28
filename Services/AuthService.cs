using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using GameApi.Data;
using GameApi.DTOs;
using GameApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MySqlConnector;

namespace GameApi.Services;

public sealed record JwtSettings(string Issuer, string Audience, SymmetricSecurityKey Key);

public sealed class AuthService(GameDbContext db, IPasswordHasher<Account> hasher, JwtSettings jwt)
{
    private const int DuplicateEntryErrorNumber = 1062;

    public async Task<AccountDto?> RegisterAsync(CredentialsDto request, CancellationToken cancellationToken)
    {
        var account = new Account { Username = request.Username };
        account.PasswordHash = hasher.HashPassword(account, request.Password);
        db.Accounts.Add(account);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is MySqlException { Number: DuplicateEntryErrorNumber })
        {
            return null;
        }

        return new AccountDto(account.Id, account.Username, account.CreatedAt);
    }

    public async Task<LoginDto?> LoginAsync(CredentialsDto request, CancellationToken cancellationToken)
    {
        var account = await db.Accounts.SingleOrDefaultAsync(
            account => account.Username == request.Username, cancellationToken);
        if (account is null)
            return null;

        var result = hasher.VerifyHashedPassword(account, account.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
            return null;

        var now = DateTime.UtcNow;
        var token = new JwtSecurityToken(
            jwt.Issuer,
            jwt.Audience,
            [new Claim(JwtRegisteredClaimNames.Sub, account.Id.ToString(CultureInfo.InvariantCulture))],
            notBefore: now,
            expires: now.AddDays(1),
            signingCredentials: new SigningCredentials(jwt.Key, SecurityAlgorithms.HmacSha256));
        return new LoginDto(new JwtSecurityTokenHandler().WriteToken(token), account.Username);
    }
}
