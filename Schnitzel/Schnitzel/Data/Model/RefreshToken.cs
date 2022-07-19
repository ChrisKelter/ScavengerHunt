using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Schnitzel.Data.Model;

/// <summary>
/// RefreshToken entity for storing all important data regarding the refresh tokens
/// </summary>
public class RefreshToken
{
    [Key]
    [JsonIgnore]
    public int Id { get; set; }
        
    public string Token { get; set; } = null!;
    public DateTime Expires { get; set; }
    public bool IsExpired => DateTime.UtcNow >= Expires;
    public DateTime Created { get; set; } = DateTime.UtcNow;
    public DateTime? Revoked { get; set; }
    public bool IsActive => Revoked == null && !IsExpired;

    public ApplicationUser User { get; set; } = null!;
}