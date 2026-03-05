using Microsoft.Maui.Networking;

namespace MauiApp_Project.Services;

/// <summary>
/// Реализация проверки доступности сети через MAUI Connectivity.
/// </summary>
public class ConnectivityService : IConnectivityService
{
    /// <inheritdoc />
    public bool IsNetworkAvailable =>
        Connectivity.Current.NetworkAccess == NetworkAccess.Internet;

    /// <inheritdoc />
    public Task<bool> IsNetworkAvailableAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(IsNetworkAvailable);
}
