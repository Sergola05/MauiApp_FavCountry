using System.Globalization;

namespace MauiApp_Project.Converters;

/// <summary>Преобразует коллекцию в строку (через запятую).</summary>
public class CollectionToStrConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var prefix = parameter?.ToString() ?? "";
        if (value is null) return prefix;
        if (value is System.Collections.IEnumerable en)
            return prefix + string.Join(", ", en.Cast<object>().Select(o => o?.ToString() ?? ""));
        return prefix + (value.ToString() ?? "");
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotImplementedException();
}
