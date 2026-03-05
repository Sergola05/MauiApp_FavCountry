namespace MauiApp_Project;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		var window = new Window(new AppShell())
		{
			Title = "Country Explorer"
		};

#if WINDOWS
		// Окно Windows: минимальный и стартовый размер, чтобы контент не обрезался
		window.MinimumWidth = 400;
		window.MinimumHeight = 550;
		window.Width = 480;
		window.Height = 800;
#endif

		return window;
	}
}