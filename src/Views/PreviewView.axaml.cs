using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Formix.Views;

public partial class PreviewView : UserControl
{
    public PreviewView()
    {
        InitializeComponent();
    }

    private void OnWindowConfigurationButtonClick(object? sender, RoutedEventArgs e)
    {
        WindowConfigurationPopup.IsOpen = !WindowConfigurationPopup.IsOpen;
    }
}
