using System.Collections.Generic;
using Avalonia.Media;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using Formix.Resources;

namespace Formix.ViewModels;

public partial class TextBlockViewModel : NodeViewModel
{
    public const string DefaultTextAlignment = "Esquerda";

    public static IReadOnlyList<string> TextAlignments { get; } =
        ["Esquerda", "Direita", "Centralizado"];

    public const string DefaultFontWeight = "Normal";

    public static IReadOnlyList<string> FontWeights { get; } =
        ["Normal", "Negrito", "Fino"];

    public TextBlockViewModel()
    {
        Name = Strings.TextBlock_DefaultName;
    }

    [ObservableProperty]
    public partial string Text { get; set; } = Strings.TextBlock_DefaultText;

    [ObservableProperty]
    public partial double FontSize { get; set; } = 14;

    [ObservableProperty]
    public partial string TextAlignment { get; set; } = DefaultTextAlignment;

    [ObservableProperty]
    public partial string FontWeight { get; set; } = DefaultFontWeight;

    [ObservableProperty]
    public partial Color Color { get; set; } = GetDefaultColor();

    private static Color GetDefaultColor() =>
        App.Current?.ActualThemeVariant == ThemeVariant.Dark ? Colors.White : Colors.Black;
}
