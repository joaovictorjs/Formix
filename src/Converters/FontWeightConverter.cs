using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Formix.ViewModels;

namespace Formix.Converters;

public class FontWeightConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value switch
        {
            TextBlockViewModel.DefaultFontWeight => Avalonia.Media.FontWeight.Normal,
            "Negrito" => Avalonia.Media.FontWeight.Bold,
            "Fino" => Avalonia.Media.FontWeight.Light,
            _ => Avalonia.Media.FontWeight.Normal
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
