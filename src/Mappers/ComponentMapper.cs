using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Formix.Models;
using Formix.ViewModels;
using AvaloniaFontWeight = Avalonia.Media.FontWeight;
using AvaloniaOrientation = Avalonia.Layout.Orientation;
using AvaloniaTextAlignment = Avalonia.Media.TextAlignment;

namespace Formix.Mappers;

public static class ComponentMapper
{
    public static Component ToModel(ComponentViewModel viewModel)
    {
        var margin = new ComponentMargin(
            viewModel.MarginLeft,
            viewModel.MarginTop,
            viewModel.MarginRight,
            viewModel.MarginBottom);

        return viewModel switch
        {
            TextComponentViewModel vm => new TextComponent
            {
                Id = vm.Id,
                Name = vm.Name,
                Margin = margin,
                Text = vm.Text,
                FontSize = vm.FontSize,
                Alignment = ToModel(vm.Alignment),
                FontWeight = ToModel(vm.FontWeight)
            },
            TextInputComponentViewModel vm => new TextInputComponent
            {
                Id = vm.Id,
                Name = vm.Name,
                Margin = margin,
                Binding = vm.Binding,
                Label = vm.Label,
                Placeholder = vm.Placeholder
            },
            DateInputComponentViewModel vm => new DateInputComponent
            {
                Id = vm.Id,
                Name = vm.Name,
                Margin = margin,
                Binding = vm.Binding,
                Label = vm.Label
            },
            ComboBoxComponentViewModel vm => new ComboBoxComponent
            {
                Id = vm.Id,
                Name = vm.Name,
                Margin = margin,
                Binding = vm.Binding,
                Label = vm.Label,
                Placeholder = vm.Placeholder,
                Options = [.. vm.Options.Select(o => new ComboBoxOption
                {
                    Label = o.Label,
                    Value = o.Value
                })]
            },
            CheckBoxComponentViewModel vm => new CheckBoxComponent
            {
                Id = vm.Id,
                Name = vm.Name,
                Margin = margin,
                Binding = vm.Binding,
                Label = vm.Label,
                IsChecked = vm.IsChecked
            },
            GroupComponentViewModel vm => new GroupComponent
            {
                Id = vm.Id,
                Name = vm.Name,
                Margin = margin,
                Orientation = ToModel(vm.Orientation),
                Spacing = vm.Spacing,
                Children = vm.Children is null ? [] : [.. vm.Children.Select(ToModel)]
            },
            _ => throw new NotSupportedException($"Unsupported component type: {viewModel.GetType().Name}")
        };
    }

    public static ComponentViewModel ToViewModel(Component model)
    {
        ComponentViewModel viewModel = model switch
        {
            TextComponent m => new TextComponentViewModel
            {
                Id = m.Id,
                Text = m.Text ?? string.Empty,
                FontSize = m.FontSize > 0 ? m.FontSize : 14,
                Alignment = ToViewModel(m.Alignment),
                FontWeight = ToViewModel(m.FontWeight)
            },
            TextInputComponent m => new TextInputComponentViewModel
            {
                Id = m.Id,
                Binding = m.Binding,
                Label = m.Label,
                Placeholder = m.Placeholder ?? string.Empty
            },
            DateInputComponent m => new DateInputComponentViewModel
            {
                Id = m.Id,
                Binding = m.Binding,
                Label = m.Label
            },
            ComboBoxComponent m => CreateComboBoxViewModel(m),
            CheckBoxComponent m => new CheckBoxComponentViewModel
            {
                Id = m.Id,
                Binding = m.Binding,
                Label = m.Label,
                IsChecked = m.IsChecked
            },
            GroupComponent m => CreateGroupViewModel(m),
            _ => throw new NotSupportedException($"Unsupported component type: {model.GetType().Name}")
        };

        ApplyBaseProperties(viewModel, model);
        return viewModel;
    }

    public static ObservableCollection<ComponentViewModel> ToViewModels(IEnumerable<Component>? models)
    {
        var components = new ObservableCollection<ComponentViewModel>();

        if (models is null)
        {
            return components;
        }

        foreach (var component in models)
        {
            if (component is null)
            {
                continue;
            }

            components.Add(ToViewModel(component));
        }

        return components;
    }

    private static ComboBoxComponentViewModel CreateComboBoxViewModel(ComboBoxComponent model)
    {
        var comboBox = new ComboBoxComponentViewModel
        {
            Id = model.Id,
            Binding = model.Binding,
            Label = model.Label,
            Placeholder = model.Placeholder ?? string.Empty
        };

        if (model.Options is not null)
        {
            foreach (var option in model.Options)
            {
                if (option is null)
                {
                    continue;
                }

                comboBox.Options.Add(new ComboBoxOptionViewModel
                {
                    Label = option.Label ?? string.Empty,
                    Value = option.Value ?? string.Empty
                });
            }
        }

        return comboBox;
    }

    private static GroupComponentViewModel CreateGroupViewModel(GroupComponent model)
    {
        var group = new GroupComponentViewModel
        {
            Id = model.Id,
            Orientation = ToViewModel(model.Orientation),
            Spacing = model.Spacing >= 0 ? model.Spacing : 0
        };

        if (model.Children is not null && group.Children is not null)
        {
            foreach (var child in model.Children)
            {
                if (child is null)
                {
                    continue;
                }

                var childViewModel = ToViewModel(child);
                childViewModel.Parent = group;
                group.Children.Add(childViewModel);
            }
        }

        return group;
    }

    private static void ApplyBaseProperties(ComponentViewModel viewModel, Component model)
    {
        var margin = model.Margin ?? ComponentMargin.Zero;
        viewModel.Name = model.Name ?? string.Empty;
        viewModel.MarginLeft = margin.Left;
        viewModel.MarginTop = margin.Top;
        viewModel.MarginRight = margin.Right;
        viewModel.MarginBottom = margin.Bottom;
    }

    private static TextAlignment ToModel(AvaloniaTextAlignment alignment) => alignment switch
    {
        AvaloniaTextAlignment.Left => TextAlignment.Left,
        AvaloniaTextAlignment.Center => TextAlignment.Center,
        AvaloniaTextAlignment.Right => TextAlignment.Right,
        AvaloniaTextAlignment.Justify => TextAlignment.Justify,
        AvaloniaTextAlignment.End => TextAlignment.Right,
        _ => TextAlignment.Left
    };

    private static FontWeight ToModel(AvaloniaFontWeight fontWeight) => fontWeight switch
    {
        AvaloniaFontWeight.Thin => FontWeight.Thin,
        AvaloniaFontWeight.ExtraLight => FontWeight.ExtraLight,
        AvaloniaFontWeight.Light => FontWeight.Light,
        AvaloniaFontWeight.SemiLight => FontWeight.SemiLight,
        AvaloniaFontWeight.Normal => FontWeight.Normal,
        AvaloniaFontWeight.Medium => FontWeight.Medium,
        AvaloniaFontWeight.SemiBold => FontWeight.SemiBold,
        AvaloniaFontWeight.Bold => FontWeight.Bold,
        AvaloniaFontWeight.ExtraBold => FontWeight.ExtraBold,
        AvaloniaFontWeight.Black => FontWeight.Black,
        AvaloniaFontWeight.ExtraBlack => FontWeight.ExtraBlack,
        _ => FontWeight.Normal
    };

    private static GroupOrientation ToModel(AvaloniaOrientation orientation) => orientation switch
    {
        AvaloniaOrientation.Horizontal => GroupOrientation.Horizontal,
        _ => GroupOrientation.Vertical
    };

    private static AvaloniaTextAlignment ToViewModel(TextAlignment alignment) => alignment switch
    {
        TextAlignment.Left => AvaloniaTextAlignment.Left,
        TextAlignment.Center => AvaloniaTextAlignment.Center,
        TextAlignment.Right => AvaloniaTextAlignment.Right,
        TextAlignment.Justify => AvaloniaTextAlignment.Justify,
        _ => AvaloniaTextAlignment.Left
    };

    private static AvaloniaFontWeight ToViewModel(FontWeight fontWeight) => fontWeight switch
    {
        FontWeight.Thin => AvaloniaFontWeight.Thin,
        FontWeight.ExtraLight => AvaloniaFontWeight.ExtraLight,
        FontWeight.Light => AvaloniaFontWeight.Light,
        FontWeight.SemiLight => AvaloniaFontWeight.SemiLight,
        FontWeight.Normal => AvaloniaFontWeight.Normal,
        FontWeight.Medium => AvaloniaFontWeight.Medium,
        FontWeight.SemiBold => AvaloniaFontWeight.SemiBold,
        FontWeight.Bold => AvaloniaFontWeight.Bold,
        FontWeight.ExtraBold => AvaloniaFontWeight.ExtraBold,
        FontWeight.Black => AvaloniaFontWeight.Black,
        FontWeight.ExtraBlack => AvaloniaFontWeight.ExtraBlack,
        _ => AvaloniaFontWeight.Normal
    };

    private static AvaloniaOrientation ToViewModel(GroupOrientation orientation) => orientation switch
    {
        GroupOrientation.Horizontal => AvaloniaOrientation.Horizontal,
        _ => AvaloniaOrientation.Vertical
    };
}
