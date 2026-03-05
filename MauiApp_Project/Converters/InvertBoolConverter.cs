using System.Globalization;

namespace MauiApp_Project.Converters;

/// <summary>Инвертирует bool.</summary>
public class InvertBoolConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is bool b ? !b : (object?)false;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is bool b ? !b : (object?)false;
}
