using System;
using CommunityToolkit.Mvvm.ComponentModel;
using Formix.Models;
using Formix.Resources;

namespace Formix.ViewModels;

public partial class OutputPropsViewModel : ObservableObject
{
    public static OutputFormat[] AvailableFormats { get; } = Enum.GetValues<OutputFormat>();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsHtmlFormat))]
    public partial OutputFormat Format { get; set; } = OutputFormat.Csv;

    [ObservableProperty]
    public partial string HtmlTemplate { get; set; } = Strings.HtmlTemplate_Default;

    public bool IsHtmlFormat => Format == OutputFormat.Html;
}
