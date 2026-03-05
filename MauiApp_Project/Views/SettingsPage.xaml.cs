using MauiApp_Project.ViewModels;

namespace MauiApp_Project.Views;

public partial class SettingsPage : ContentPage
{
	public SettingsPage()
	{
		InitializeComponent();
		if (Application.Current?.Handler?.MauiContext?.Services is IServiceProvider sp)
			BindingContext = sp.GetService<SettingsViewModel>();
	}
}
