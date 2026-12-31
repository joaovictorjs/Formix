using CommunityToolkit.Mvvm.ComponentModel;

namespace Formix.ViewModels;

public enum CenterPanelMode
{
    Preview,
    Query,
    Html
}

public partial class CenterPanelViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPreviewMode))]
    [NotifyPropertyChangedFor(nameof(IsQueryMode))]
    [NotifyPropertyChangedFor(nameof(IsHtmlMode))]
    [NotifyPropertyChangedFor(nameof(IsCodeEditorMode))]
    public partial CenterPanelMode Mode { get; set; } = CenterPanelMode.Preview;

    public bool IsPreviewMode => Mode == CenterPanelMode.Preview;

    public bool IsQueryMode => Mode == CenterPanelMode.Query;

    public bool IsHtmlMode => Mode == CenterPanelMode.Html;

    public bool IsCodeEditorMode => IsQueryMode || IsHtmlMode;
}
