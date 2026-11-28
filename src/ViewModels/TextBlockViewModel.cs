using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Formix.ViewModels;

public partial class TextBlockViewModel : NodeViewModel
{
    public const string DefaultTextAlignment = "Esquerda";

    public static IReadOnlyList<string> TextAlignments { get; } =
        ["Esquerda", "Direita", "Centralizado"];

    public TextBlockViewModel()
    {
        Name = "Texto";
    }

    [ObservableProperty]
    public partial string Text { get; set; } = "Texto";

    [ObservableProperty]
    public partial double FontSize { get; set; } = 14;

    [ObservableProperty]
    public partial string TextAlignment { get; set; } = DefaultTextAlignment;
}
