using MauiApp_Project.ViewModels;

namespace MauiApp_Project.Views;

public partial class CountriesPage : ContentPage
{
	public CountriesPage()
	{
		InitializeComponent();
		if (Application.Current?.Handler?.MauiContext?.Services is IServiceProvider sp)
			BindingContext = sp.GetService<CountriesViewModel>();
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if (BindingContext is CountriesViewModel vm)
			await vm.LoadCommand.ExecuteAsync(null);
	}

	private async void OnCountrySelected(object? sender, SelectionChangedEventArgs e)
	{
		if (e.CurrentSelection?.FirstOrDefault() is MauiApp_Project.Models.Country country && country.Cca3 is { } cca3)
		{
			CountriesList.SelectedItem = null;
			await Shell.Current.GoToAsync($"CountryDetail?cca3={Uri.EscapeDataString(cca3)}");
		}
	}
}
