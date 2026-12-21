using System;
using System.Globalization;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Media;
using Formix.Resources;

namespace Formix.Converters;

public sealed class FontWeightToLocalizedTextConverter : IValueConverter
{
    private static readonly (FontWeight Weight, Func<string> GetLabel)[] WeightLabels =
    [
        (FontWeight.Thin, () => Strings.FontWeight_Thin),
        (FontWeight.ExtraLight, () => Strings.FontWeight_ExtraLight),
        (FontWeight.Light, () => Strings.FontWeight_Light),
        (FontWeight.SemiLight, () => Strings.FontWeight_SemiLight),
        (FontWeight.Normal, () => Strings.FontWeight_Normal),
        (FontWeight.Medium, () => Strings.FontWeight_Medium),
        (FontWeight.SemiBold, () => Strings.FontWeight_SemiBold),
        (FontWeight.Bold, () => Strings.FontWeight_Bold),
        (FontWeight.ExtraBold, () => Strings.FontWeight_ExtraBold),
        (FontWeight.Black, () => Strings.FontWeight_Black),
        (FontWeight.ExtraBlack, () => Strings.FontWeight_ExtraBlack)
    ];

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not FontWeight fontWeight)
        {
            return BindingOperations.DoNothing;
        }

        return fontWeight switch
        {
            FontWeight.Thin => Strings.FontWeight_Thin,
            FontWeight.ExtraLight => Strings.FontWeight_ExtraLight,
            FontWeight.Light => Strings.FontWeight_Light,
            FontWeight.SemiLight => Strings.FontWeight_SemiLight,
            FontWeight.Normal => Strings.FontWeight_Normal,
            FontWeight.Medium => Strings.FontWeight_Medium,
            FontWeight.SemiBold => Strings.FontWeight_SemiBold,
            FontWeight.Bold => Strings.FontWeight_Bold,
            FontWeight.ExtraBold => Strings.FontWeight_ExtraBold,
            FontWeight.Black => Strings.FontWeight_Black,
            FontWeight.ExtraBlack => Strings.FontWeight_ExtraBlack,
            _ => fontWeight.ToString()
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string text)
        {
            return BindingOperations.DoNothing;
        }

        foreach (var (weight, getLabel) in WeightLabels)
        {
            if (string.Equals(text, getLabel(), StringComparison.CurrentCultureIgnoreCase))
            {
                return weight;
            }
        }

        return BindingOperations.DoNothing;
    }
}
