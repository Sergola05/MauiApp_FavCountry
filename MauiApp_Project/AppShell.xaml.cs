using MauiApp_Project.Views;

namespace MauiApp_Project;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute("CountryDetail", typeof(CountryDetailPage));

		// При переключении на вкладку «Страны» всегда показывать список, а не экран детали
		PropertyChanged += OnShellPropertyChanged;
	}

	private async void OnShellPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
	{
		if (e.PropertyName != nameof(CurrentItem)) return;
		try
		{
			var section = CurrentItem?.CurrentItem as ShellSection;
			bool isCountriesTab = section?.Route == "Countries" || section?.Title == "Страны";
			if (!isCountriesTab || section?.Navigation.NavigationStack.Count <= 1) return;
			await MainThread.InvokeOnMainThreadAsync(async () =>
			{
				if (section.Navigation.NavigationStack.Count > 1)
					await section.Navigation.PopToRootAsync(false);
			});
		}
		catch
		{
			// игнорируем ошибки навигации
		}
	}
}
