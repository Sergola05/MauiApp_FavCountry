namespace MauiApp_Project.Models;

/// <summary>
/// Модель страны из REST API (RestCountries).
/// </summary>
public class Country
{
    public CountryName? Name { get; set; }
    public string? Cca2 { get; set; }
    public string? Cca3 { get; set; }
    public List<string>? Capital { get; set; }
    public string? Region { get; set; }
    public string? Subregion { get; set; }
    public long? Population { get; set; }
    public string? Flag { get; set; }
    public Dictionary<string, string>? Flags { get; set; }
    public List<string>? Languages { get; set; }
    public Dictionary<string, CurrencyInfo>? Currencies { get; set; }

    /// <summary>Отображаемое название страны.</summary>
    public string DisplayName => Name?.Common ?? Cca2 ?? "—";

    /// <summary>URL флага (PNG).</summary>
    public string? FlagUrl => Flags?.GetValueOrDefault("png") ?? Flag;
}

/// <summary>Вложенная модель названия страны из API.</summary>
public class CountryName
{
    public string? Common { get; set; }
    public string? Official { get; set; }
}

/// <summary>Валюта (упрощённо).</summary>
public class CurrencyInfo
{
    public string? Name { get; set; }
    public string? Symbol { get; set; }
}
