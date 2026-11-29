using System.Collections.Generic;
using Avalonia.Media;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using Formix.Resources;

namespace Formix.ViewModels;

public partial class TextBlockViewModel : NodeViewModel
{
    public static IReadOnlyList<KeyValuePair<Avalonia.Media.TextAlignment, string>> TextAlignments { get; } =
    [
        new(Avalonia.Media.TextAlignment.Left, Strings.TextAlignment_Left),
        new(Avalonia.Media.TextAlignment.Right, Strings.TextAlignment_Right),
        new(Avalonia.Media.TextAlignment.Center, Strings.TextAlignment_Center),
    ];

    public static IReadOnlyList<KeyValuePair<Avalonia.Media.FontWeight, string>> FontWeights { get; } =
    [
        new(Avalonia.Media.FontWeight.Thin, Strings.FontWeight_Thin),
        new(Avalonia.Media.FontWeight.Normal, Strings.FontWeight_Normal),
        new(Avalonia.Media.FontWeight.Bold, Strings.FontWeight_Bold),
    ];

    public TextBlockViewModel()
    {
        Name = Strings.TextBlock_DefaultName;
    }

    [ObservableProperty]
    public partial string Text { get; set; } = Strings.TextBlock_DefaultText;

    [ObservableProperty]
    public partial double FontSize { get; set; } = 14;

    [ObservableProperty]
    public partial TextAlignment TextAlignment { get; set; } = Avalonia.Media.TextAlignment.Left;

    [ObservableProperty]
    public partial FontWeight FontWeight { get; set; } = Avalonia.Media.FontWeight.Normal;

    [ObservableProperty]
    public partial Color Color { get; set; } = GetDefaultColor();

    private static Color GetDefaultColor() =>
        App.Current?.ActualThemeVariant == ThemeVariant.Dark ? Colors.White : Colors.Black;
}
