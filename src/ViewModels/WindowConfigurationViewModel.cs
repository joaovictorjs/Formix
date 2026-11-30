using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Formix.ViewModels;

public partial class WindowConfigurationViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Title { get; set; } = "Formix";

    [ObservableProperty]
    public partial bool AutoWidth { get; set; } = true;

    [ObservableProperty]
    public partial double Width { get; set; } = 600;

    [ObservableProperty]
    public partial bool AutoHeight { get; set; } = true;

    [ObservableProperty]
    public partial double Height { get; set; } = 600;

    [ObservableProperty]
    public partial bool Resizable { get; set; }

    public SizeToContent SizeMode => (AutoWidth, AutoHeight) switch
    {
        (true, true) => SizeToContent.WidthAndHeight,
        (true, false) => SizeToContent.Width,
        (false, true) => SizeToContent.Height,
        _ => SizeToContent.Manual
    };

    public double EffectiveWidth => AutoWidth ? double.NaN : Width;

    public double EffectiveHeight => AutoHeight ? double.NaN : Height;
}
