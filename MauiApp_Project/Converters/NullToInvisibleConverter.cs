using System.Globalization;

namespace MauiApp_Project.Converters;

/// <summary>Скрывает элемент, если value == null.</summary>
public class NullToInvisibleConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is not null;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotImplementedException();
}
