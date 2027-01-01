using System;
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

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);

        if (DataContext is RunnerViewModel viewModel)
        {
            if (viewModel.IsUsernameRequired)
            {
                UsernameTextBox.Focus();
            }
            else if (viewModel.IsPasswordRequired)
            {
                PasswordTextBox.Focus();
            }
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        if (DataContext is RunnerViewModel viewModel)
        {
            viewModel.TestConnectionCommand.Cancel();
        }

        base.OnClosed(e);
    }
}
