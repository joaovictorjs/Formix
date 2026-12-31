using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Styling;
using AvaloniaEdit.TextMate;
using TextMateSharp.Grammars;

namespace Formix.Views;

public partial class HtmlView : UserControl
{
    private const double MinFontSize = 8;
    private const double MaxFontSize = 36;
    private const double FontSizeStep = 2;

    private readonly RegistryOptions _registryOptions;
    private readonly TextMate.Installation _textMateInstallation;

    public HtmlView()
    {
        InitializeComponent();

        _registryOptions = new RegistryOptions(GetThemeName());
        _textMateInstallation = HtmlEditor.InstallTextMate(_registryOptions);

        var htmlLanguage = _registryOptions.GetLanguageByExtension(".html");
        if (htmlLanguage is not null)
        {
            _textMateInstallation.SetGrammar(_registryOptions.GetScopeByLanguageId(htmlLanguage.Id));
        }

        HtmlEditor.AddHandler(PointerWheelChangedEvent, OnEditorPointerWheelChanged, RoutingStrategies.Tunnel);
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
        HtmlEditor.FontSize = Math.Clamp(HtmlEditor.FontSize + delta, MinFontSize, MaxFontSize);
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
