using Avalonia.Controls;
using Formix.ViewModels;

namespace Formix.Views;

public partial class FormRunnerWindow : Window
{
    public FormRunnerWindow()
    {
        InitializeComponent();
    }

    public FormRunnerWindow(FormRunnerViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
