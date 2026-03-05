using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp_Project.Services;

namespace MauiApp_Project.ViewModels;

/// <summary>
/// ViewModel экрана настроек (Preferences, информация о приложении).
/// </summary>
public partial class SettingsViewModel : ObservableObject
{
    private readonly IPreferencesService _preferences;
    private const string DarkModeKey = "dark_mode";
    private const string NotificationsKey = "notifications_enabled";

    [ObservableProperty]
    private bool _isDarkMode;

    [ObservableProperty]
    private bool _notificationsEnabled;

    public string AppVersion => AppInfo.Current.VersionString;
    public string AppName => AppInfo.Current.Name;

    public SettingsViewModel(IPreferencesService preferences)
    {
        _preferences = preferences;
        LoadSettings();
    }

    private void LoadSettings()
    {
        IsDarkMode = _preferences.Get(DarkModeKey, false);
        NotificationsEnabled = _preferences.Get(NotificationsKey, true);
    }

    partial void OnIsDarkModeChanged(bool value)
    {
        _preferences.Set(DarkModeKey, value);
        Application.Current!.UserAppTheme = value ? AppTheme.Dark : AppTheme.Light;
    }

    partial void OnNotificationsEnabledChanged(bool value)
    {
        _preferences.Set(NotificationsKey, value);
    }
}
