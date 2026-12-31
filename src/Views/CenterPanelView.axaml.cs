using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;

namespace Formix.Views;

public partial class CenterPanelView : UserControl
{
    public CenterPanelView()
    {
        InitializeComponent();
    }

    private void OnZoomInClick(object? sender, RoutedEventArgs e)
    {
        PreviewView.ZoomIn();
    }

    private void OnZoomOutClick(object? sender, RoutedEventArgs e)
    {
        PreviewView.ZoomOut();
    }

    private void OnPanModeChanged(object? sender, RoutedEventArgs e)
    {
        PreviewView.SetPanMode(sender is ToggleButton { IsChecked: true });
    }

    private void OnResetZoomClick(object? sender, RoutedEventArgs e)
    {
        PreviewView.ResetZoom();
    }

    private void OnIncreaseFontSizeClick(object? sender, RoutedEventArgs e)
    {
        if (HtmlView.IsVisible)
        {
            HtmlView.IncreaseFontSize();
        }
        else
        {
            QueryView.IncreaseFontSize();
        }
    }

    private void OnDecreaseFontSizeClick(object? sender, RoutedEventArgs e)
    {
        if (HtmlView.IsVisible)
        {
            HtmlView.DecreaseFontSize();
        }
        else
        {
            QueryView.DecreaseFontSize();
        }
    }
}
