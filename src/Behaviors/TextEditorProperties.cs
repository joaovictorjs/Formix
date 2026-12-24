using System;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls.Documents;
using Avalonia.Data;
using AvaloniaEdit;
using AvaloniaEdit.Editing;
using Formix.Controls;

namespace Formix.Behaviors;

public static class TextEditorProperties
{
    private sealed class SyncState
    {
        public bool IsUpdating;
    }

    private static readonly ConditionalWeakTable<TextEditor, SyncState> States = new();

    public static readonly AttachedProperty<string?> TextProperty =
        AvaloniaProperty.RegisterAttached<TextEditor, string?>(
            "Text",
            typeof(TextEditorProperties),
            defaultValue: null,
            defaultBindingMode: BindingMode.TwoWay);

    public static readonly AttachedProperty<bool> HighlightCurrentLineProperty =
        AvaloniaProperty.RegisterAttached<TextEditor, bool>(
            "HighlightCurrentLine",
            typeof(TextEditorProperties),
            defaultValue: false);

    static TextEditorProperties()
    {
        TextProperty.Changed.AddClassHandler<TextEditor>(OnTextChanged);
        HighlightCurrentLineProperty.Changed.AddClassHandler<TextEditor>(OnHighlightCurrentLineChanged);
        TextEditor.ShowLineNumbersProperty.Changed.AddClassHandler<TextEditor>(OnShowLineNumbersChanged);
    }

    public static string? GetText(TextEditor element) => element.GetValue(TextProperty);

    public static void SetText(TextEditor element, string? value) => element.SetValue(TextProperty, value);

    public static bool GetHighlightCurrentLine(TextEditor element) =>
        element.GetValue(HighlightCurrentLineProperty);

    public static void SetHighlightCurrentLine(TextEditor element, bool value) =>
        element.SetValue(HighlightCurrentLineProperty, value);

    private static void OnHighlightCurrentLineChanged(TextEditor editor, AvaloniaPropertyChangedEventArgs e)
    {
        var enabled = e.GetNewValue<bool>();
        editor.Options.HighlightCurrentLine = enabled;
        if (enabled && editor.ShowLineNumbers)
        {
            ReplaceLineNumberMargin(editor);
        }
    }

    private static void OnShowLineNumbersChanged(TextEditor editor, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.GetNewValue<bool>() && GetHighlightCurrentLine(editor))
        {
            ReplaceLineNumberMargin(editor);
        }
    }

    private static void ReplaceLineNumberMargin(TextEditor editor)
    {
        var leftMargins = editor.TextArea.LeftMargins;

        for (var i = leftMargins.Count - 1; i >= 0; i--)
        {
            if (DottedLineMargin.IsDottedLineMargin(leftMargins[i]))
            {
                leftMargins.RemoveAt(i);
            }
        }

        for (var i = 0; i < leftMargins.Count; i++)
        {
            if (leftMargins[i] is LineNumberMargin and not EditorLineNumberMargin)
            {
                var customMargin = new EditorLineNumberMargin();
                customMargin.Bind(
                    TextElement.ForegroundProperty,
                    editor.GetObservable(TextEditor.LineNumbersForegroundProperty));
                leftMargins[i] = customMargin;
                break;
            }
        }
    }

    private static void OnTextChanged(TextEditor editor, AvaloniaPropertyChangedEventArgs e)
    {
        if (!States.TryGetValue(editor, out var state))
        {
            state = new SyncState();
            States.Add(editor, state);
            editor.TextChanged += OnEditorTextChanged;
        }

        if (state.IsUpdating)
        {
            return;
        }

        var newText = e.NewValue as string ?? string.Empty;
        if (string.Equals(editor.Text, newText, StringComparison.Ordinal))
        {
            return;
        }

        state.IsUpdating = true;
        try
        {
            var caretOffset = editor.CaretOffset;
            editor.Text = newText;
            editor.CaretOffset = Math.Clamp(caretOffset, 0, newText.Length);
        }
        finally
        {
            state.IsUpdating = false;
        }
    }

    private static void OnEditorTextChanged(object? sender, EventArgs e)
    {
        if (sender is not TextEditor editor || !States.TryGetValue(editor, out var state) || state.IsUpdating)
        {
            return;
        }

        state.IsUpdating = true;
        try
        {
            SetText(editor, editor.Text ?? string.Empty);
        }
        finally
        {
            state.IsUpdating = false;
        }
    }
}
