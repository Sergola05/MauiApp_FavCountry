using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp_Project.Models;
using MauiApp_Project.Services;

namespace MauiApp_Project.ViewModels;

/// <summary>
/// ViewModel экрана детальной информации о стране.
/// </summary>
public partial class CountryDetailViewModel : ObservableObject
{
    private readonly ICountryApiService _api;
    private readonly IFavoritesRepository _favorites;
    private readonly IConnectivityService _connectivity;

    [ObservableProperty]
    private Country? _country;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private bool _isFavorite;

    [ObservableProperty]
    private string _favoriteButtonText = "В избранное";

    public string? Cca3 { get; set; }

    public bool IsContentVisible => !IsBusy;
    public bool IsErrorMessageVisible => !string.IsNullOrWhiteSpace(ErrorMessage);

    public CountryDetailViewModel(ICountryApiService api, IFavoritesRepository favorites, IConnectivityService connectivity)
    {
        _api = api;
        _favorites = favorites;
        _connectivity = connectivity;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (string.IsNullOrWhiteSpace(Cca3) || IsBusy) return;
        ErrorMessage = null;
        if (!_connectivity.IsNetworkAvailable)
        {
            ErrorMessage = "Нет доступа к интернету. Можно добавить в избранное.";
            Country = DefaultCountries.Get().FirstOrDefault(c => string.Equals(c.Cca3, Cca3, StringComparison.OrdinalIgnoreCase));
            if (Country is not null)
            {
                await _favorites.InitializeAsync().ConfigureAwait(false);
                await RefreshFavoriteStateAsync().ConfigureAwait(false);
            }
            return;
        }

        IsBusy = true;
        try
        {
            await _favorites.InitializeAsync().ConfigureAwait(false);
            Country = await _api.GetByCca3Async(Cca3!).ConfigureAwait(false);
            if (Country is null)
            {
                ErrorMessage = "Страна не найдена.";
                Country = DefaultCountries.Get().FirstOrDefault(c => string.Equals(c.Cca3, Cca3, StringComparison.OrdinalIgnoreCase));
            }
            await RefreshFavoriteStateAsync().ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            Country ??= DefaultCountries.Get().FirstOrDefault(c => string.Equals(c.Cca3, Cca3, StringComparison.OrdinalIgnoreCase));
            if (Country is not null)
                await RefreshFavoriteStateAsync().ConfigureAwait(false);
        }
        finally
        {
            IsBusy = false;
            OnPropertyChanged(nameof(IsContentVisible));
            OnPropertyChanged(nameof(IsErrorMessageVisible));
        }
    }

    partial void OnIsBusyChanged(bool value) => OnPropertyChanged(nameof(IsContentVisible));
    partial void OnErrorMessageChanged(string? value) => OnPropertyChanged(nameof(IsErrorMessageVisible));

    [RelayCommand]
    private async Task ToggleFavoriteAsync()
    {
        if (Country is null) return;
        await _favorites.InitializeAsync().ConfigureAwait(false);
        if (IsFavorite)
        {
            await _favorites.RemoveAsync(Country.Cca3!).ConfigureAwait(false);
            IsFavorite = false;
            FavoriteButtonText = "В избранное";
        }
        else
        {
            if (await _favorites.IsFavoriteAsync(Country.Cca3!).ConfigureAwait(false))
            {
                IsFavorite = true;
                FavoriteButtonText = "Удалить из избранного";
                return;
            }
            await _favorites.AddAsync(new FavoriteCountry
            {
                Cca3 = Country.Cca3!.ToUpperInvariant(),
                Name = Country.DisplayName,
                Cca2 = Country.Cca2,
                Population = Country.Population ?? 0,
                Region = Country.Region,
                FlagUrl = Country.FlagUrl
            }).ConfigureAwait(false);
            IsFavorite = true;
            FavoriteButtonText = "Удалить из избранного";
        }
    }

    private async Task RefreshFavoriteStateAsync()
    {
        if (Country?.Cca3 is null) return;
        IsFavorite = await _favorites.IsFavoriteAsync(Country.Cca3).ConfigureAwait(false);
        FavoriteButtonText = IsFavorite ? "Удалить из избранного" : "В избранное";
    }
}
