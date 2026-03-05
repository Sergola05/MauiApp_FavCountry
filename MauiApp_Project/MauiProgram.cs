using System.Net.Http;
using Microsoft.Extensions.Logging;
using MauiApp_Project.Services;
using MauiApp_Project.ViewModels;
using MauiApp_Project.Views;

namespace MauiApp_Project;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		// Явно разрешаем TLS 1.2+ (на части устройств/эмуляторов иначе падает SSL handshake)
		System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12 | System.Net.SecurityProtocolType.Tls13;

		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		// HttpClient с обработчиком, который настраивает SSL (помогает при "SSL connection could not be established")
		var handler = new HttpClientHandler();
#if DEBUG
		// Только для отладки: не проверять сертификат (эмулятор, прокси, некорректные часы).
		// В Release не используйте — это небезопасно.
		handler.ServerCertificateCustomValidationCallback = (_, _2, _3, _4) => true;
#endif
		builder.Services.AddSingleton(new HttpClient(handler));
		builder.Services.AddSingleton<ICountryApiService, CountryApiService>();
		builder.Services.AddSingleton<IFavoritesRepository, FavoritesRepository>();
		builder.Services.AddSingleton<IConnectivityService, ConnectivityService>();
		builder.Services.AddSingleton<IPreferencesService, PreferencesService>();

		// ViewModels (transient для страниц)
		builder.Services.AddTransient<CountriesViewModel>();
		builder.Services.AddTransient<CountryDetailViewModel>();
		builder.Services.AddTransient<FavoritesViewModel>();
		builder.Services.AddTransient<SettingsViewModel>();

		// Страницы
		builder.Services.AddTransient<CountriesPage>();
		builder.Services.AddTransient<CountryDetailPage>();
		builder.Services.AddTransient<FavoritesPage>();
		builder.Services.AddTransient<SettingsPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
