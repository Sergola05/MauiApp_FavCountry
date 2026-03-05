namespace MauiApp_Project.Services;

/// <summary>
/// Обёртка над платформенной проверкой сети (Connectivity).
/// </summary>
public interface IConnectivityService
{
    bool IsNetworkAvailable { get; }
    Task<bool> IsNetworkAvailableAsync(CancellationToken cancellationToken = default);
}
