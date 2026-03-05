using MauiApp_Project.ViewModels;

namespace MauiApp_Project.Views;

public partial class CountryDetailPage : ContentPage, IQueryAttributable
{
	public CountryDetailPage()
	{
		InitializeComponent();
		if (Application.Current?.Handler?.MauiContext?.Services is IServiceProvider sp)
			BindingContext = sp.GetService<CountryDetailViewModel>();
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		if (BindingContext is CountryDetailViewModel vm && query.TryGetValue("cca3", out var val))
		{
			vm.Cca3 = val?.ToString();
			_ = vm.LoadCommand.ExecuteAsync(null);
		}
	}
}
