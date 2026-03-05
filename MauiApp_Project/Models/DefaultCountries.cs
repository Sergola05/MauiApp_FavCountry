namespace MauiApp_Project.Models;

/// <summary>
/// Пять стран по умолчанию: отображаются сразу при открытии экрана (Россия, Китай, США, Германия, Великобритания).
/// </summary>
public static class DefaultCountries
{
    private const string FlagBase = "https://flagcdn.com/w160/";

    public static IReadOnlyList<Country> Get()
    {
        return new List<Country>
        {
            Create("Россия", "RU", "RUS", "Europe", 144_100_000),
            Create("Китай", "CN", "CHN", "Asia", 1_425_700_000),
            Create("США", "US", "USA", "Americas", 339_996_000),
            Create("Германия", "DE", "DEU", "Europe", 84_270_000),
            Create("Великобритания", "GB", "GBR", "Europe", 67_790_000)
        };
    }

    private static Country Create(string name, string cca2, string cca3, string region, long population)
    {
        return new Country
        {
            Name = new CountryName { Common = name, Official = name },
            Cca2 = cca2,
            Cca3 = cca3,
            Region = region,
            Population = population,
            Flags = new Dictionary<string, string> { ["png"] = FlagBase + cca2.ToLowerInvariant() + ".png" }
        };
    }
}
