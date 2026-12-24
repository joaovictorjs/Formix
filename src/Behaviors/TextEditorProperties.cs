using System;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Data;
using AvaloniaEdit;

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

    static TextEditorProperties()
    {
        TextProperty.Changed.AddClassHandler<TextEditor>(OnTextChanged);
    }

    public static string? GetText(TextEditor element) => element.GetValue(TextProperty);

    public static void SetText(TextEditor element, string? value) => element.SetValue(TextProperty, value);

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
