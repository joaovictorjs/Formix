using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace Formix.Controls;

[TemplatePart("PART_TextBlock", typeof(TextBlock))]
[TemplatePart("PART_TextBox", typeof(TextBox))]
[PseudoClasses(":editing")]
public class EditableTextBlock : TemplatedControl
{
    public static readonly StyledProperty<string?> TextProperty =
        AvaloniaProperty.Register<EditableTextBlock, string?>(
            nameof(Text),
            defaultBindingMode: BindingMode.TwoWay);

    public static readonly StyledProperty<bool> IsEditingProperty =
        AvaloniaProperty.Register<EditableTextBlock, bool>(nameof(IsEditing));

    private TextBox? _textBox;

    public string? Text
    {
        get => GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public bool IsEditing
    {
        get => GetValue(IsEditingProperty);
        set => SetValue(IsEditingProperty, value);
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        if (_textBox is not null)
        {
            _textBox.KeyDown -= OnTextBoxKeyDown;
            _textBox.LostFocus -= OnTextBoxLostFocus;
        }

        _textBox = e.NameScope.Find<TextBox>("PART_TextBox");

        if (_textBox is not null)
        {
            _textBox.KeyDown += OnTextBoxKeyDown;
            _textBox.LostFocus += OnTextBoxLostFocus;
        }
    }

    protected override void OnDoubleTapped(TappedEventArgs e)
    {
        base.OnDoubleTapped(e);

        if (!IsEditing)
        {
            IsEditing = true;
            e.Handled = true;
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == IsEditingProperty)
        {
            var isEditing = change.GetNewValue<bool>();
            PseudoClasses.Set(":editing", isEditing);

            if (isEditing && _textBox is not null)
            {
                _textBox.Text = Text;
                Dispatcher.Post(() =>
                {
                    if (IsEditing && _textBox is not null)
                    {
                        _textBox.Focus();
                        _textBox.SelectAll();
                    }
                }, DispatcherPriority.Input);
            }
        }
    }

    private void CommitEdit()
    {
        if (!IsEditing)
        {
            return;
        }

        if (_textBox is not null)
        {
            SetCurrentValue(TextProperty, _textBox.Text);
        }

        IsEditing = false;
    }

    private void CancelEdit()
    {
        if (!IsEditing)
        {
            return;
        }

        if (_textBox is not null)
        {
            _textBox.Text = Text;
        }

        IsEditing = false;
    }

    private void OnTextBoxKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            CommitEdit();
            e.Handled = true;
        }
        else if (e.Key == Key.Escape)
        {
            CancelEdit();
            e.Handled = true;
        }
    }

    private void OnTextBoxLostFocus(object? sender, RoutedEventArgs e)
    {
        CommitEdit();
    }
}
