using Avalonia.Controls;
using Formix.ViewModels;

namespace Formix.Views;

public partial class RunnerWindow : Window
{
    public RunnerWindow()
    {
        InitializeComponent();
    }

    public RunnerWindow(RunnerViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
