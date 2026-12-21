using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using Formix.Resources;

namespace Formix.ViewModels;

public partial class TextComponentViewModel : ComponentViewModel
{
    public static IReadOnlyList<FontWeight> AvailableFontWeights { get; } =
    [
        FontWeight.Thin,
        FontWeight.ExtraLight,
        FontWeight.Light,
        FontWeight.Normal,
        FontWeight.Medium,
        FontWeight.SemiBold,
        FontWeight.Bold,
        FontWeight.ExtraBold,
        FontWeight.Black
    ];

    public TextComponentViewModel()
    {
        Name = Strings.CommandBar_Text;
    }

    [ObservableProperty]
    public partial string Text { get; set; } = Strings.CommandBar_Text;

    [ObservableProperty]
    public partial double FontSize { get; set; } = 14;

    [ObservableProperty]
    public partial TextAlignment Alignment { get; set; } = TextAlignment.Left;

    [ObservableProperty]
    public partial FontWeight FontWeight { get; set; } = FontWeight.Normal;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Margin))]
    public partial double MarginLeft { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Margin))]
    public partial double MarginRight { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Margin))]
    public partial double MarginTop { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Margin))]
    public partial double MarginBottom { get; set; }

    public Thickness Margin => new(MarginLeft, MarginTop, MarginRight, MarginBottom);
}
