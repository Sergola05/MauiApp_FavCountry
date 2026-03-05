using MauiApp_Project.Models;

namespace MauiApp_Project.Services;

/// <summary>
/// Репозиторий избранных стран (локальное хранилище SQLite).
/// </summary>
public interface IFavoritesRepository
{
    Task<IReadOnlyList<FavoriteCountry>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<FavoriteCountry?> GetByCca3Async(string cca3, CancellationToken cancellationToken = default);
    Task AddAsync(FavoriteCountry item, CancellationToken cancellationToken = default);
    Task RemoveAsync(string cca3, CancellationToken cancellationToken = default);
    Task<bool> IsFavoriteAsync(string cca3, CancellationToken cancellationToken = default);
    Task InitializeAsync(CancellationToken cancellationToken = default);
}
