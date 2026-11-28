using System.Text.Json.Serialization;

namespace GameApi.Models;

public sealed class Account
{
    public int Id { get; set; }
    public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
    public required string Username { get; set; }
    [JsonIgnore]
    public string PasswordHash { get; set; } = string.Empty;
    public ICollection<Character> Characters { get; } = new List<Character>();
}
