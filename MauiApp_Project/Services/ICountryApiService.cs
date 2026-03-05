namespace MauiApp_Project.Services;

/// <summary>
/// Сервис для получения данных о странах через REST API.
/// </summary>
public interface ICountryApiService
{
    /// <summary>Загрузить список всех стран.</summary>
    Task<IReadOnlyList<Models.Country>> GetAllCountriesAsync(CancellationToken cancellationToken = default);

    /// <summary>Загрузить страну по коду cca3.</summary>
    Task<Models.Country?> GetByCca3Async(string cca3, CancellationToken cancellationToken = default);

    /// <summary>Сбросить кэш списка (при следующем GetAllCountriesAsync будет запрос в сеть).</summary>
    void InvalidateCache();
}
