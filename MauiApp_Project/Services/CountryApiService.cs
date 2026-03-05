using System.Net.Http.Json;
using System.Text.Json;
using MauiApp_Project.Models;

namespace MauiApp_Project.Services;

/// <summary>
/// Реализация работы с REST API RestCountries (https://restcountries.com).
/// Кэш в памяти: повторные запросы списка возвращаются мгновенно.
/// </summary>
public class CountryApiService : ICountryApiService
{
    private readonly HttpClient _httpClient;
    private List<Country>? _cachedAllCountries;
    private readonly SemaphoreSlim _loadLock = new(1, 1);

    private const string BaseUrl = "https://restcountries.com/v3.1/";
    /// <summary>Минимум полей для списка — быстрее ответ и меньше трафика.</summary>
    private const string ListFields = "name,cca2,cca3,region,population,flags";
    private const string FullFields = "name,cca2,cca3,capital,region,subregion,population,flags,languages,currencies";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public CountryApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(BaseUrl);
        _httpClient.Timeout = TimeSpan.FromSeconds(20);
        _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Country>> GetAllCountriesAsync(CancellationToken cancellationToken = default)
    {
        await _loadLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_cachedAllCountries is { Count: > 0 })
                return _cachedAllCountries;

            var list = await _httpClient
                .GetFromJsonAsync<List<CountryDto>>($"all?fields={ListFields}", JsonOptions, cancellationToken)
                .ConfigureAwait(false);
            var result = list?.Select(Map).ToList() ?? new List<Country>();
            _cachedAllCountries = result.OrderBy(c => c.DisplayName).ToList();
            return _cachedAllCountries;
        }
        finally
        {
            _loadLock.Release();
        }
    }

    /// <inheritdoc />
    public void InvalidateCache() => _cachedAllCountries = null;

    /// <inheritdoc />
    public async Task<Country?> GetByCca3Async(string cca3, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient
            .GetAsync($"alpha/{cca3}?fields={FullFields}", cancellationToken)
            .ConfigureAwait(false);
        if (!response.IsSuccessStatusCode) return null;
        var json = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(json)) return null;

        CountryDto? dto = null;
        try
        {
            var first = json.TrimStart();
            if (first.StartsWith("["))
            {
                var list = JsonSerializer.Deserialize<List<CountryDto>>(json, JsonOptions);
                dto = list?.FirstOrDefault();
            }
            else if (first.StartsWith("{"))
            {
                dto = JsonSerializer.Deserialize<CountryDto>(json, JsonOptions);
            }
        }
        catch (JsonException)
        {
            return null;
        }

        return dto is null ? null : Map(dto);
    }

    private static Country Map(CountryDto dto)
    {
        var lang = dto.Languages is null ? null : string.Join(", ", dto.Languages.Values);
        return new Country
        {
            Name = dto.Name is null ? null : new CountryName { Common = dto.Name.Common, Official = dto.Name.Official },
            Cca2 = dto.Cca2,
            Cca3 = dto.Cca3,
            Capital = dto.Capital,
            Region = dto.Region,
            Subregion = dto.Subregion,
            Population = dto.Population,
            Flag = dto.Flag,
            Flags = dto.Flags,
            Languages = lang is null ? null : new List<string> { lang },
            Currencies = dto.Currencies
        };
    }

    /// <summary>DTO для десериализации JSON API (поля совпадают с ответом).</summary>
    private class CountryDto
    {
        public CountryNameDto? Name { get; set; }
        public string? Cca2 { get; set; }
        public string? Cca3 { get; set; }
        public List<string>? Capital { get; set; }
        public string? Region { get; set; }
        public string? Subregion { get; set; }
        public long? Population { get; set; }
        public string? Flag { get; set; }
        public Dictionary<string, string>? Flags { get; set; }
        public Dictionary<string, string>? Languages { get; set; }
        public Dictionary<string, CurrencyInfo>? Currencies { get; set; }
    }

    private class CountryNameDto
    {
        public string? Common { get; set; }
        public string? Official { get; set; }
    }
}
