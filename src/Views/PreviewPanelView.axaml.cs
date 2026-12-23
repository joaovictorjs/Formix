using Avalonia.Controls;
using Avalonia.Controls.PanAndZoom;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace Formix.Views;

public partial class PreviewPanelView : UserControl
{
    private static readonly Cursor MoveCursor = new(StandardCursorType.SizeAll);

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

    private void OnPanModeChanged(object? sender, RoutedEventArgs e)
    {
        var isPanMode = sender is ToggleButton { IsChecked: true };

        ZoomBorder.PanButton = isPanMode ? ButtonName.Left : ButtonName.Middle;
        ZoomBorder.Cursor = isPanMode ? MoveCursor : null;
        PreviewWindow.IsHitTestVisible = !isPanMode;
    }

    private void OnResetZoomClick(object? sender, RoutedEventArgs e)
    {
        ZoomBorder.ResetMatrix();
    }
}

