using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Formix.Behaviors;

public static class NumericUpDownProperties
{
    public static readonly AttachedProperty<bool> FallbackToMinimumOnLostFocusProperty =
        AvaloniaProperty.RegisterAttached<NumericUpDown, bool>(
            "FallbackToMinimumOnLostFocus",
            typeof(NumericUpDownProperties),
            defaultValue: false);

    static NumericUpDownProperties()
    {
        FallbackToMinimumOnLostFocusProperty.Changed.AddClassHandler<NumericUpDown>(
            OnFallbackToMinimumOnLostFocusChanged);
    }

    public static bool GetFallbackToMinimumOnLostFocus(NumericUpDown element) =>
        element.GetValue(FallbackToMinimumOnLostFocusProperty);

    public static void SetFallbackToMinimumOnLostFocus(NumericUpDown element, bool value) =>
        element.SetValue(FallbackToMinimumOnLostFocusProperty, value);

    private static void OnFallbackToMinimumOnLostFocusChanged(
        NumericUpDown numericUpDown,
        AvaloniaPropertyChangedEventArgs e)
    {
        numericUpDown.LostFocus -= OnNumericUpDownLostFocus;

        if (e.GetNewValue<bool>())
        {
            numericUpDown.LostFocus += OnNumericUpDownLostFocus;
        }
    }

    private static void OnNumericUpDownLostFocus(object? sender, RoutedEventArgs e)
    {
        if (sender is not NumericUpDown numericUpDown || numericUpDown.IsKeyboardFocusWithin)
        {
            return;
        }

        if (numericUpDown.Value is null)
        {
            var fallback = numericUpDown.Minimum > decimal.MinValue ? numericUpDown.Minimum : 0m;
            numericUpDown.SetCurrentValue(NumericUpDown.ValueProperty, fallback);
        }
    }
}
