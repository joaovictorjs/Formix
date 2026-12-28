using System;
using System.Globalization;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Formix.Models;

namespace Formix.Converters;

public sealed class DatabaseProviderToTextConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not DatabaseProvider provider)
        {
            return BindingOperations.DoNothing;
        }

        return provider switch
        {
            DatabaseProvider.PostgreSql => "PostgreSQL",
            DatabaseProvider.MySql => "MySQL / MariaDB",
            DatabaseProvider.Sqlite => "SQLite",
            DatabaseProvider.SqlServer => "SQL Server",
            _ => provider.ToString()
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        BindingOperations.DoNothing;
}
