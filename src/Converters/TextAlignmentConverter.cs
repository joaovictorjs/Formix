using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;
using Formix.ViewModels;

namespace Formix.Converters;

public class TextAlignmentConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value switch
        {
            TextBlockViewModel.DefaultTextAlignment => Avalonia.Media.TextAlignment.Left,
            "Centralizado" => Avalonia.Media.TextAlignment.Center,
            "Direita" => Avalonia.Media.TextAlignment.Right,
            _ => Avalonia.Media.TextAlignment.Left
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
