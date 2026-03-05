using SQLite;
using MauiApp_Project.Models;

namespace MauiApp_Project.Services;

/// <summary>
/// Локальное хранилище избранных стран в SQLite.
/// </summary>
public class FavoritesRepository : IFavoritesRepository
{
    private SQLiteAsyncConnection? _db;
    private readonly string _dbPath;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    public FavoritesRepository()
    {
        _dbPath = Path.Combine(FileSystem.AppDataDirectory, "country_explorer.db3");
    }

    /// <inheritdoc />
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await _initLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_db is not null) return;
            _db = new SQLiteAsyncConnection(_dbPath);
            await _db.CreateTableAsync<FavoriteCountry>().ConfigureAwait(false);
        }
        finally
        {
            _initLock.Release();
        }
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<FavoriteCountry>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await EnsureInitializedAsync(cancellationToken).ConfigureAwait(false);
        var list = await _db!.Table<FavoriteCountry>().OrderByDescending(x => x.AddedAt).ToListAsync().ConfigureAwait(false);
        // Один раз на Cca3 — без дубликатов (на случай старых данных в БД)
        return list.GroupBy(x => x.Cca3, StringComparer.OrdinalIgnoreCase).Select(g => g.First()).ToList();
    }

    /// <inheritdoc />
    public async Task<FavoriteCountry?> GetByCca3Async(string cca3, CancellationToken cancellationToken = default)
    {
        await EnsureInitializedAsync(cancellationToken).ConfigureAwait(false);
        return await _db!.Table<FavoriteCountry>().Where(x => x.Cca3 == cca3).FirstOrDefaultAsync().ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task AddAsync(FavoriteCountry item, CancellationToken cancellationToken = default)
    {
        await EnsureInitializedAsync(cancellationToken).ConfigureAwait(false);
        await _db!.InsertOrReplaceAsync(item).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task RemoveAsync(string cca3, CancellationToken cancellationToken = default)
    {
        await EnsureInitializedAsync(cancellationToken).ConfigureAwait(false);
        await _db!.Table<FavoriteCountry>().DeleteAsync(x => x.Cca3 == cca3).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<bool> IsFavoriteAsync(string cca3, CancellationToken cancellationToken = default)
    {
        var existing = await GetByCca3Async(cca3, cancellationToken).ConfigureAwait(false);
        return existing is not null;
    }

    private async Task EnsureInitializedAsync(CancellationToken cancellationToken)
    {
        if (_db is null) await InitializeAsync(cancellationToken).ConfigureAwait(false);
    }
}
