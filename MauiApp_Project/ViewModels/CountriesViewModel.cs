using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp_Project.Models;
using MauiApp_Project.Services;

namespace MauiApp_Project.ViewModels;

/// <summary>
/// ViewModel экрана списка стран (главный экран).
/// </summary>
public partial class CountriesViewModel : ObservableObject
{
    private readonly ICountryApiService _api;
    private readonly IConnectivityService _connectivity;
    private readonly IFavoritesRepository _favorites;
    private List<Country> _allCountries = new();

    [ObservableProperty]
    private ObservableCollection<Country> _countries = new();

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private bool _hasNoNetwork;

    /// <summary>Текст подсказки при загрузке.</summary>
    public string LoadingHint => "Первая загрузка может занять несколько секунд. Дальше список открывается мгновенно.";

    /// <summary>Список виден, когда не идёт загрузка.</summary>
    public bool IsListVisible => !IsBusy;
    /// <summary>Сообщение об ошибке видно, когда оно не пустое.</summary>
    public bool IsErrorMessageVisible => !string.IsNullOrWhiteSpace(ErrorMessage);

    public CountriesViewModel(ICountryApiService api, IConnectivityService connectivity, IFavoritesRepository favorites)
    {
        _api = api;
        _connectivity = connectivity;
        _favorites = favorites;
        // Пять стран по умолчанию (Россия, Китай, США, Германия, Великобритания) — видны сразу
        _allCountries = DefaultCountries.Get().ToList();
        ApplySearch();
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy) return;
        HasNoNetwork = false;
        ErrorMessage = null;
        OnPropertyChanged(nameof(IsErrorMessageVisible));
        if (!_connectivity.IsNetworkAvailable)
        {
            HasNoNetwork = true;
            ErrorMessage = "Нет доступа к интернету. Показаны страны по умолчанию.";
            _allCountries = DefaultCountries.Get().ToList();
            ApplySearch();
            return;
        }

        IsBusy = true;
        try
        {
            await _favorites.InitializeAsync().ConfigureAwait(false);
            var list = await _api.GetAllCountriesAsync().ConfigureAwait(false);
            _allCountries = list.Count > 0 ? list.ToList() : DefaultCountries.Get().ToList();
            ApplySearch();
        }
        catch (OperationCanceledException) { /* таймаут или отмена */ }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка загрузки: {ex.Message}";
            _allCountries = DefaultCountries.Get().ToList();
            ApplySearch();
        }
        finally
        {
            IsBusy = false;
            OnPropertyChanged(nameof(IsListVisible));
            OnPropertyChanged(nameof(IsErrorMessageVisible));
        }
    }

    /// <summary>Обновить список из сети (pull-to-refresh): сбрасывает кэш и загружает заново.</summary>
    [RelayCommand]
    private async Task RefreshAsync()
    {
        _api.InvalidateCache();
        await LoadAsync().ConfigureAwait(false);
    }

    partial void OnIsBusyChanged(bool value) => OnPropertyChanged(nameof(IsListVisible));
    partial void OnErrorMessageChanged(string? value) => OnPropertyChanged(nameof(IsErrorMessageVisible));

    [RelayCommand]
    private void Search()
    {
        ApplySearch();
    }

    partial void OnSearchTextChanged(string value)
    {
        ApplySearch();
    }

    private void ApplySearch()
    {
        var query = (SearchText ?? "").Trim().ToLowerInvariant();
        var filtered = string.IsNullOrEmpty(query)
            ? _allCountries
            : _allCountries.Where(c =>
                c.DisplayName.ToLowerInvariant().Contains(query) ||
                (c.Region?.ToLowerInvariant().Contains(query) ?? false) ||
                (c.Cca2?.ToLowerInvariant().Contains(query) ?? false)).ToList();

        Countries.Clear();
        foreach (var c in filtered)
            Countries.Add(c);
    }

    [RelayCommand]
    private async Task OpenCountryAsync(Country? country)
    {
        if (country?.Cca3 is null) return;
        await Shell.Current.GoToAsync($"CountryDetail?cca3={Uri.EscapeDataString(country.Cca3)}");
    }
}
