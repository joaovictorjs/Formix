using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Formix.ViewModels;

public enum RightPanelTab
{
    Properties,
    General,
    Connection
}

public partial class RightPanelViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPropertiesTabSelected))]
    [NotifyPropertyChangedFor(nameof(IsGeneralTabSelected))]
    [NotifyPropertyChangedFor(nameof(IsConnectionTabSelected))]
    public partial RightPanelTab SelectedTab { get; set; } = RightPanelTab.Properties;

    public bool IsPropertiesTabSelected => SelectedTab == RightPanelTab.Properties;

    public bool IsGeneralTabSelected => SelectedTab == RightPanelTab.General;

    public bool IsConnectionTabSelected => SelectedTab == RightPanelTab.Connection;

    [RelayCommand]
    private void SelectPropertiesTab() => SelectedTab = RightPanelTab.Properties;

    [RelayCommand]
    private void SelectGeneralTab() => SelectedTab = RightPanelTab.General;

    [RelayCommand]
    private void SelectConnectionTab() => SelectedTab = RightPanelTab.Connection;
}
