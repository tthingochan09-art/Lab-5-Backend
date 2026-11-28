using GameApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GameApi.Data;

public sealed class GameDbContext(DbContextOptions<GameDbContext> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Character> Characters => Set<Character>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasCharSet("utf8mb4");

        var accounts = modelBuilder.Entity<Account>();
        accounts.Property(account => account.Username).HasMaxLength(50);
        accounts.Property(account => account.PasswordHash).HasMaxLength(255);
        accounts.HasIndex(account => account.Username).IsUnique();
        accounts.HasMany(account => account.Characters)
            .WithOne()
            .HasForeignKey(character => character.AccountId);

        var characters = modelBuilder.Entity<Character>();
        characters.Property(character => character.Name).HasMaxLength(50);
        characters.Property(character => character.Class).HasMaxLength(30);
        characters.Property(character => character.Level).HasDefaultValue(1);
        characters.Property(character => character.HP).HasDefaultValue(100);
    }
}
