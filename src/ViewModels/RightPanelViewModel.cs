using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Formix.ViewModels;

public enum RightPanelTab
{
    Properties,
    Window,
    Connection
}

public partial class RightPanelViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPropertiesTabSelected))]
    [NotifyPropertyChangedFor(nameof(IsWindowTabSelected))]
    [NotifyPropertyChangedFor(nameof(IsConnectionTabSelected))]
    public partial RightPanelTab SelectedTab { get; set; } = RightPanelTab.Properties;

    public bool IsPropertiesTabSelected => SelectedTab == RightPanelTab.Properties;

    public bool IsWindowTabSelected => SelectedTab == RightPanelTab.Window;

    public bool IsConnectionTabSelected => SelectedTab == RightPanelTab.Connection;

    [RelayCommand]
    private void SelectPropertiesTab() => SelectedTab = RightPanelTab.Properties;

    [RelayCommand]
    private void SelectWindowTab() => SelectedTab = RightPanelTab.Window;

    [RelayCommand]
    private void SelectConnectionTab() => SelectedTab = RightPanelTab.Connection;
}
