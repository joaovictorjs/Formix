using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace Formix.Controls;

public class GroupPanel : Panel
{
    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<GroupPanel, Orientation>(
            nameof(Orientation),
            defaultValue: Orientation.Vertical);

    public static readonly StyledProperty<double> SpacingProperty =
        AvaloniaProperty.Register<GroupPanel, double>(nameof(Spacing));

    static GroupPanel()
    {
        AffectsMeasure<GroupPanel>(OrientationProperty, SpacingProperty);
        AffectsArrange<GroupPanel>(OrientationProperty, SpacingProperty);
    }

    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    public double Spacing
    {
        get => GetValue(SpacingProperty);
        set => SetValue(SpacingProperty, value);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var visibleCount = 0;
        foreach (var child in Children)
        {
            if (child.IsVisible)
            {
                visibleCount++;
            }
        }

        if (visibleCount == 0)
        {
            return default;
        }

        var spacing = Spacing;
        var totalSpacing = spacing * (visibleCount - 1);

        if (Orientation == Orientation.Horizontal)
        {
            var isWidthFinite = !double.IsInfinity(availableSize.Width);
            var childAvailableWidth = isWidthFinite
                ? Math.Max(0, (availableSize.Width - totalSpacing) / visibleCount)
                : double.PositiveInfinity;
            var childAvailableSize = new Size(childAvailableWidth, availableSize.Height);

            double maxChildWidth = 0;
            double maxHeight = 0;

            foreach (var child in Children)
            {
                if (!child.IsVisible)
                {
                    continue;
                }

                child.Measure(childAvailableSize);
                maxChildWidth = Math.Max(maxChildWidth, child.DesiredSize.Width);
                maxHeight = Math.Max(maxHeight, child.DesiredSize.Height);
            }

            var desiredWidth = isWidthFinite
                ? availableSize.Width
                : maxChildWidth * visibleCount + totalSpacing;

            return new Size(desiredWidth, maxHeight);
        }

        var verticalAvailableSize = new Size(availableSize.Width, double.PositiveInfinity);
        double maxWidth = 0;
        double totalHeight = totalSpacing;

        foreach (var child in Children)
        {
            if (!child.IsVisible)
            {
                continue;
            }

            child.Measure(verticalAvailableSize);
            maxWidth = Math.Max(maxWidth, child.DesiredSize.Width);
            totalHeight += child.DesiredSize.Height;
        }

        return new Size(maxWidth, totalHeight);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var visibleCount = 0;
        foreach (var child in Children)
        {
            if (child.IsVisible)
            {
                visibleCount++;
            }
        }

        if (visibleCount == 0)
        {
            return finalSize;
        }

        var spacing = Spacing;

        if (Orientation == Orientation.Horizontal)
        {
            var totalSpacing = spacing * (visibleCount - 1);
            var childWidth = Math.Max(0, (finalSize.Width - totalSpacing) / visibleCount);
            double x = 0;

            foreach (var child in Children)
            {
                if (!child.IsVisible)
                {
                    continue;
                }

                child.Arrange(new Rect(x, 0, childWidth, finalSize.Height));
                x += childWidth + spacing;
            }

            return finalSize;
        }

        double y = 0;
        foreach (var child in Children)
        {
            if (!child.IsVisible)
            {
                continue;
            }

            var childHeight = child.DesiredSize.Height;
            child.Arrange(new Rect(0, y, finalSize.Width, childHeight));
            y += childHeight + spacing;
        }

        return finalSize;
    }
}
