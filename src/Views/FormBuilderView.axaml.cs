using Avalonia.Controls;
using Formix.ViewModels;

namespace Formix.Views;

public partial class FormBuilderView : UserControl
{
    public FormBuilderView()
    {
        InitializeComponent();
    }

    public FormBuilderView(FormBuilderViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}

