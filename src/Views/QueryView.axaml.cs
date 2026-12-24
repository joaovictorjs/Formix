using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Styling;
using AvaloniaEdit.TextMate;
using TextMateSharp.Grammars;

namespace Formix.Views;

public partial class QueryView : UserControl
{
    private const double MinFontSize = 8;
    private const double MaxFontSize = 36;
    private const double FontSizeStep = 2;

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

        QueryEditor.AddHandler(PointerWheelChangedEvent, OnEditorPointerWheelChanged, RoutingStrategies.Tunnel);
        ActualThemeVariantChanged += OnActualThemeVariantChanged;
    }

    public void IncreaseFontSize() => AdjustFontSize(FontSizeStep);

    public void DecreaseFontSize() => AdjustFontSize(-FontSizeStep);

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        ApplyTheme();
    }

    private void AdjustFontSize(double delta)
    {
        QueryEditor.FontSize = Math.Clamp(QueryEditor.FontSize + delta, MinFontSize, MaxFontSize);
    }

    private void OnEditorPointerWheelChanged(object? sender, PointerWheelEventArgs e)
    {
        if (!e.KeyModifiers.HasFlag(KeyModifiers.Control))
        {
            return;
        }

        if (e.Delta.Y > 0)
        {
            IncreaseFontSize();
            e.Handled = true;
        }
        else if (e.Delta.Y < 0)
        {
            DecreaseFontSize();
            e.Handled = true;
        }
    }

    private void OnActualThemeVariantChanged(object? sender, EventArgs e) => ApplyTheme();

    private void ApplyTheme() =>
        _textMateInstallation.SetTheme(_registryOptions.LoadTheme(GetThemeName()));

    private ThemeName GetThemeName() =>
        ActualThemeVariant == ThemeVariant.Dark ? ThemeName.DarkPlus : ThemeName.LightPlus;
}
