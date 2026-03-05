using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp_Project.Models;
using MauiApp_Project.Services;

namespace MauiApp_Project.ViewModels;

/// <summary>
/// ViewModel экрана избранных стран (локальное хранилище).
/// </summary>
public partial class FavoritesViewModel : ObservableObject
{
    private readonly IFavoritesRepository _favorites;

    [ObservableProperty]
    private ObservableCollection<FavoriteCountry> _items = new();

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private bool _isEmpty;

    /// <summary>Список избранного виден, когда он не пуст.</summary>
    public bool IsListVisible => !IsEmpty;

    public FavoritesViewModel(IFavoritesRepository favorites)
    {
        _favorites = favorites;
    }

    partial void OnIsEmptyChanged(bool value) => OnPropertyChanged(nameof(IsListVisible));

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            await _favorites.InitializeAsync();
            var list = await _favorites.GetAllAsync().ConfigureAwait(false);
            var distinct = list.GroupBy(x => x.Cca3, StringComparer.OrdinalIgnoreCase).Select(g => g.First()).ToList();
            Items.Clear();
            foreach (var item in distinct)
                Items.Add(item);
            IsEmpty = Items.Count == 0;
            OnPropertyChanged(nameof(IsListVisible));
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task OpenCountryAsync(FavoriteCountry? item)
    {
        if (item?.Cca3 is null) return;
        await Shell.Current.GoToAsync($"CountryDetail?cca3={Uri.EscapeDataString(item.Cca3)}");
    }

    [RelayCommand]
    private async Task RemoveAsync(FavoriteCountry? item)
    {
        if (item?.Cca3 is null) return;
        var cca3 = item.Cca3;
        await _favorites.RemoveAsync(cca3).ConfigureAwait(false);
        // Удаляем из списка все вхождения с этим Cca3 (на случай дубликатов)
        void RemoveFromList()
        {
            for (int i = Items.Count - 1; i >= 0; i--)
            {
                if (string.Equals(Items[i].Cca3, cca3, StringComparison.OrdinalIgnoreCase))
                    Items.RemoveAt(i);
            }
            IsEmpty = Items.Count == 0;
            OnPropertyChanged(nameof(IsListVisible));
        }
        if (MainThread.IsMainThread)
            RemoveFromList();
        else
            MainThread.BeginInvokeOnMainThread(RemoveFromList);
        // Сразу переходим на вкладку «Страны»
        await Shell.Current.GoToAsync("//Countries").ConfigureAwait(false);
    }
}
