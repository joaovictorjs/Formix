using Avalonia.Controls;
using Avalonia.Controls.PanAndZoom;
using Avalonia.Input;

namespace Formix.Views;

public partial class PreviewView : UserControl
{
    private static readonly Cursor MoveCursor = new(StandardCursorType.SizeAll);

    public PreviewView()
    {
        InitializeComponent();
    }

    public void ZoomIn()
    {
        ZoomBorder.ZoomIn();
    }

    public void ZoomOut()
    {
        ZoomBorder.ZoomOut();
    }

    public void SetPanMode(bool isPanMode)
    {
        ZoomBorder.PanButton = isPanMode ? ButtonName.Left : ButtonName.Middle;
        ZoomBorder.Cursor = isPanMode ? MoveCursor : null;
        PreviewWindow.IsHitTestVisible = !isPanMode;
    }

    public void ResetZoom()
    {
        ZoomBorder.ResetMatrix();
    }
}

