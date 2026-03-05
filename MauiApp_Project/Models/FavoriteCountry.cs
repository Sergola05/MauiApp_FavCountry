using SQLite;

namespace MauiApp_Project.Models;

/// <summary>
/// Сущность избранной страны для локального хранения в SQLite.
/// </summary>
[Table("favorites")]
public class FavoriteCountry
{
    [PrimaryKey, MaxLength(3)]
    public string Cca3 { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(10)]
    public string? Cca2 { get; set; }

    public long Population { get; set; }

    [MaxLength(100)]
    public string? Region { get; set; }

    [MaxLength(500)]
    public string? FlagUrl { get; set; }

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}
