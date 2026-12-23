using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Formix.ViewModels;

public enum RightPanelTab
{
    Properties,
    Window
}

public partial class RightPanelViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPropertiesTabSelected))]
    [NotifyPropertyChangedFor(nameof(IsWindowTabSelected))]
    public partial RightPanelTab SelectedTab { get; set; } = RightPanelTab.Properties;

    public bool IsPropertiesTabSelected => SelectedTab == RightPanelTab.Properties;

    public bool IsWindowTabSelected => SelectedTab == RightPanelTab.Window;

    [RelayCommand]
    private void SelectPropertiesTab() => SelectedTab = RightPanelTab.Properties;

    [RelayCommand]
    private void SelectWindowTab() => SelectedTab = RightPanelTab.Window;
}
