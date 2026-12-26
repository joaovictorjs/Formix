using System;
using System.Globalization;
using Avalonia.Data;
using Avalonia.Data.Converters;

namespace Formix.Converters;

public sealed class NumericUpDownDoubleConverter : IValueConverter
{
    public static NumericUpDownDoubleConverter Instance { get; } = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is double d ? (decimal)d : null;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is decimal d ? (double)d : BindingOperations.DoNothing;
}
