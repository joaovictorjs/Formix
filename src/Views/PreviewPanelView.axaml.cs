using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Formix.Views;

public partial class PreviewPanelView : UserControl
{
    public PreviewPanelView()
    {
        InitializeComponent();
    }

    private void OnZoomInClick(object? sender, RoutedEventArgs e)
    {
        ZoomBorder.ZoomIn();
    }

    private void OnZoomOutClick(object? sender, RoutedEventArgs e)
    {
        ZoomBorder.ZoomOut();
    }

    private void OnResetZoomClick(object? sender, RoutedEventArgs e)
    {
        ZoomBorder.ResetMatrix();
    }
}

