using MauiApp_Project.ViewModels;

namespace MauiApp_Project.Views;

public partial class FavoritesPage : ContentPage
{
	public FavoritesPage()
	{
		InitializeComponent();
		if (Application.Current?.Handler?.MauiContext?.Services is IServiceProvider sp)
			BindingContext = sp.GetService<FavoritesViewModel>();
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if (BindingContext is FavoritesViewModel vm)
			await vm.LoadCommand.ExecuteAsync(null);
	}

	private async void OnFavoriteSelected(object? sender, SelectionChangedEventArgs e)
	{
		if (e.CurrentSelection?.FirstOrDefault() is MauiApp_Project.Models.FavoriteCountry item && item.Cca3 is { } cca3)
		{
			FavoritesList.SelectedItem = null;
			await Shell.Current.GoToAsync($"CountryDetail?cca3={Uri.EscapeDataString(cca3)}");
		}
	}

	private async void OnSwipeDeleteInvoked(object? sender, EventArgs e)
	{
		MauiApp_Project.Models.FavoriteCountry? fav = null;
		if (sender is SwipeItem si)
		{
			if (si.Parent is SwipeView sv && sv.BindingContext is MauiApp_Project.Models.FavoriteCountry f)
				fav = f;
			else if (si.Parent is SwipeView sw && sw.Content is View content && content.BindingContext is MauiApp_Project.Models.FavoriteCountry f2)
				fav = f2;
		}
		if (fav is not null && BindingContext is FavoritesViewModel vm)
			await vm.RemoveCommand.ExecuteAsync(fav);
	}
}
