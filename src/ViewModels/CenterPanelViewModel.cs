using CommunityToolkit.Mvvm.ComponentModel;

namespace Formix.ViewModels;

public enum CenterPanelMode
{
    Preview,
    Query
}

public partial class CenterPanelViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPreviewMode))]
    [NotifyPropertyChangedFor(nameof(IsQueryMode))]
    public partial CenterPanelMode Mode { get; set; } = CenterPanelMode.Preview;

    public bool IsPreviewMode => Mode == CenterPanelMode.Preview;

    public bool IsQueryMode => Mode == CenterPanelMode.Query;
}
