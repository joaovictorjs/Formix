using System;
using System.ComponentModel;
using Avalonia;
using Avalonia.Media;
using AvaloniaEdit;
using AvaloniaEdit.Editing;
using AvaloniaEdit.Rendering;

namespace Formix.Controls;

public class EditorLineNumberMargin : LineNumberMargin
{
    public static readonly StyledProperty<Thickness> PaddingProperty =
        AvaloniaProperty.Register<EditorLineNumberMargin, Thickness>(nameof(Padding));

    private TextArea? _textArea;

    static EditorLineNumberMargin()
    {
        ClipToBoundsProperty.OverrideDefaultValue<EditorLineNumberMargin>(true);
        AffectsMeasure<EditorLineNumberMargin>(PaddingProperty);
        AffectsRender<EditorLineNumberMargin>(PaddingProperty);
    }

    public Thickness Padding
    {
        get => GetValue(PaddingProperty);
        set => SetValue(PaddingProperty, value);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var size = base.MeasureOverride(availableSize);
        return new Size(size.Width + Padding.Left + Padding.Right, size.Height);
    }

    public override void Render(DrawingContext drawingContext)
    {
        var textView = TextView;
        if (textView is { VisualLinesValid: true, Options.HighlightCurrentLine: true } &&
            textView.CurrentLineBackground is { } highlightBrush)
        {
            var currentLine = _textArea?.Caret.Line ?? textView.HighlightedLine;
            var visualLine = textView.GetVisualLine(currentLine);
            if (visualLine is not null)
            {
                var top = visualLine.VisualTop - textView.ScrollOffset.Y;
                drawingContext.DrawRectangle(
                    highlightBrush,
                    null,
                    new Rect(0, top, Bounds.Width, visualLine.Height));
            }
        }

        using (drawingContext.PushTransform(Matrix.CreateTranslation(-Padding.Right, 0)))
        {
            base.Render(drawingContext);
        }
    }

    protected override void OnTextViewChanged(TextView? oldTextView, TextView? newTextView)
    {
        if (oldTextView is not null)
        {
            oldTextView.ScrollOffsetChanged -= OnScrollOffsetChanged;
            oldTextView.OptionChanged -= OnOptionChanged;
            oldTextView.PropertyChanged -= OnTextViewPropertyChanged;
        }

        if (_textArea is not null)
        {
            _textArea.Caret.PositionChanged -= OnCaretPositionChanged;
            _textArea = null;
        }

        base.OnTextViewChanged(oldTextView, newTextView);

        if (newTextView is not null)
        {
            newTextView.ScrollOffsetChanged += OnScrollOffsetChanged;
            newTextView.OptionChanged += OnOptionChanged;
            newTextView.PropertyChanged += OnTextViewPropertyChanged;

            _textArea = newTextView.GetService(typeof(TextArea)) as TextArea;
            if (_textArea is not null)
            {
                _textArea.Caret.PositionChanged += OnCaretPositionChanged;
            }
        }
    }

    private void OnCaretPositionChanged(object? sender, EventArgs e) => InvalidateVisual();

    private void OnScrollOffsetChanged(object? sender, EventArgs e) => InvalidateVisual();

    private void OnOptionChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is null or nameof(TextEditorOptions.HighlightCurrentLine))
        {
            InvalidateVisual();
        }
    }

    private void OnTextViewPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == TextView.CurrentLineBackgroundProperty)
        {
            InvalidateVisual();
        }
    }
}
