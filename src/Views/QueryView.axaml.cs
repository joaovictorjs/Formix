using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Styling;
using AvaloniaEdit.TextMate;
using TextMateSharp.Grammars;

namespace Formix.Views;

public partial class QueryView : UserControl
{
    private readonly RegistryOptions _registryOptions;
    private readonly TextMate.Installation _textMateInstallation;

    public QueryView()
    {
        InitializeComponent();

        _registryOptions = new RegistryOptions(GetThemeName());
        _textMateInstallation = QueryEditor.InstallTextMate(_registryOptions);

        var sqlLanguage = _registryOptions.GetLanguageByExtension(".sql");
        if (sqlLanguage is not null)
        {
            _textMateInstallation.SetGrammar(_registryOptions.GetScopeByLanguageId(sqlLanguage.Id));
        }

        ActualThemeVariantChanged += OnActualThemeVariantChanged;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ApplyTheme();
    }

    private void OnActualThemeVariantChanged(object? sender, EventArgs e) => ApplyTheme();

    private void ApplyTheme() =>
        _textMateInstallation.SetTheme(_registryOptions.LoadTheme(GetThemeName()));

    private ThemeName GetThemeName() =>
        ActualThemeVariant == ThemeVariant.Dark ? ThemeName.DarkPlus : ThemeName.LightPlus;
}
