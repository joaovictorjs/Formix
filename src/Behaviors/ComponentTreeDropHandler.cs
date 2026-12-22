using System.Collections.ObjectModel;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Avalonia.Xaml.Interactions.DragAndDrop;
using Formix.ViewModels;

namespace Formix.Behaviors;

public class ComponentTreeDropHandler : DropHandlerBase
{
    private enum DropPlacement
    {
        Before,
        After,
        Inside
    }

    private const string DraggingClass = "dragging";
    private const string DropBeforeClass = "drop-before";
    private const string DropAfterClass = "drop-after";
    private const string DropInsideClass = "drop-inside";

    private TreeViewItem? _draggingItem;
    private TreeViewItem? _targetItem;

    public override bool Validate(object? sender, DragEventArgs e, object? sourceContext, object? targetContext, object? state)
    {
        return ValidateOrExecute(sender, e, sourceContext, targetContext, execute: false);
    }

    public override bool Execute(object? sender, DragEventArgs e, object? sourceContext, object? targetContext, object? state)
    {
        var result = ValidateOrExecute(sender, e, sourceContext, targetContext, execute: true);
        ClearFeedback();
        return result;
    }

    public override void Leave(object? sender, RoutedEventArgs e)
    {
        ClearFeedback();
        base.Leave(sender, e);
    }

    public override void Cancel(object? sender, RoutedEventArgs e)
    {
        ClearFeedback();
        base.Cancel(sender, e);
    }

    private bool ValidateOrExecute(
        object? sender,
        DragEventArgs e,
        object? sourceContext,
        object? targetContext,
        bool execute)
    {
        if (sourceContext is not ComponentViewModel source ||
            targetContext is not FormBuilderViewModel viewModel)
        {
            ClearFeedback();
            return false;
        }

        if (!execute)
        {
            UpdateDraggingItem(sender as TreeView, source);
        }

        var targetTreeViewItem = (e.Source as Visual)?.FindAncestorOfType<TreeViewItem>(includeSelf: true);

        if (targetTreeViewItem?.DataContext is not ComponentViewModel target)
        {
            if (execute)
            {
                MoveToEnd(viewModel, source, newParent: null, viewModel.Components);
            }
            else
            {
                var lastRootItem = FindLastRootItem(sender as TreeView, viewModel);
                UpdateTargetItem(lastRootItem, lastRootItem is not null ? DropPlacement.After : null);
            }

            return true;
        }

        if (ReferenceEquals(source, target) || IsDescendant(target, source))
        {
            if (!execute)
            {
                UpdateTargetItem(null, null);
            }

            return false;
        }

        var placement = GetDropPlacement(targetTreeViewItem, target, e);

        if (placement == DropPlacement.Inside && target.Children is { } targetChildren)
        {
            if (execute)
            {
                MoveToEnd(viewModel, source, newParent: target, targetChildren);
            }
            else
            {
                UpdateTargetItem(targetTreeViewItem, DropPlacement.Inside);
            }

            return true;
        }

        var targetParent = target.Parent;
        var targetCollection = targetParent?.Children ?? viewModel.Components;
        var targetIndex = targetCollection.IndexOf(target);

        if (targetIndex < 0)
        {
            if (!execute)
            {
                UpdateTargetItem(null, null);
            }

            return false;
        }

        if (execute)
        {
            var insertIndex = placement == DropPlacement.After ? targetIndex + 1 : targetIndex;
            MoveToIndex(viewModel, source, targetParent, targetCollection, insertIndex);
        }
        else
        {
            UpdateTargetItem(targetTreeViewItem, placement);
        }

        return true;
    }

    private void UpdateDraggingItem(TreeView? treeView, ComponentViewModel source)
    {
        var item = treeView?.GetVisualDescendants()
            .OfType<TreeViewItem>()
            .FirstOrDefault(i => ReferenceEquals(i.DataContext, source));

        if (ReferenceEquals(_draggingItem, item))
        {
            return;
        }

        _draggingItem?.Classes.Remove(DraggingClass);
        _draggingItem = item;
        _draggingItem?.Classes.Add(DraggingClass);
    }

    private void UpdateTargetItem(TreeViewItem? item, DropPlacement? placement)
    {
        if (_targetItem is not null)
        {
            _targetItem.Classes.Remove(DropBeforeClass);
            _targetItem.Classes.Remove(DropAfterClass);
            _targetItem.Classes.Remove(DropInsideClass);
        }

        _targetItem = item;

        if (_targetItem is null || placement is null)
        {
            return;
        }

        var className = placement switch
        {
            DropPlacement.Before => DropBeforeClass,
            DropPlacement.After => DropAfterClass,
            DropPlacement.Inside => DropInsideClass,
            _ => null
        };

        if (className is not null)
        {
            _targetItem.Classes.Add(className);
        }
    }

    private void ClearFeedback()
    {
        _draggingItem?.Classes.Remove(DraggingClass);
        _draggingItem = null;
        UpdateTargetItem(null, null);
    }

    private static TreeViewItem? FindLastRootItem(TreeView? treeView, FormBuilderViewModel viewModel)
    {
        var lastComponent = viewModel.Components.LastOrDefault();
        if (lastComponent is null || treeView is null)
        {
            return null;
        }

        return treeView.GetVisualDescendants()
            .OfType<TreeViewItem>()
            .FirstOrDefault(i => ReferenceEquals(i.DataContext, lastComponent));
    }

    private static DropPlacement GetDropPlacement(TreeViewItem item, ComponentViewModel target, DragEventArgs e)
    {
        var position = e.GetPosition(item);

        if (target.Children is not null)
        {
            var header = item.GetVisualDescendants()
                .OfType<ContentPresenter>()
                .FirstOrDefault(p => p.Name == "PART_HeaderPresenter");

            var headerHeight = header is { Bounds.Height: > 0 }
                ? header.Bounds.Height
                : item.Bounds.Height;

            if (headerHeight > 0)
            {
                if (position.Y < headerHeight * 0.25)
                {
                    return DropPlacement.Before;
                }

                if (position.Y > headerHeight * 0.75 && position.Y <= headerHeight)
                {
                    return DropPlacement.After;
                }
            }

            return DropPlacement.Inside;
        }

        return position.Y < item.Bounds.Height * 0.5
            ? DropPlacement.Before
            : DropPlacement.After;
    }

    private static void MoveToEnd(
        FormBuilderViewModel viewModel,
        ComponentViewModel source,
        ComponentViewModel? newParent,
        ObservableCollection<ComponentViewModel> targetCollection)
    {
        var sourceCollection = source.Parent?.Children ?? viewModel.Components;
        sourceCollection.Remove(source);
        source.Parent = newParent;
        targetCollection.Add(source);
        viewModel.SelectedComponent = source;
    }

    private static void MoveToIndex(
        FormBuilderViewModel viewModel,
        ComponentViewModel source,
        ComponentViewModel? newParent,
        ObservableCollection<ComponentViewModel> targetCollection,
        int insertIndex)
    {
        var sourceCollection = source.Parent?.Children ?? viewModel.Components;
        var sourceIndex = sourceCollection.IndexOf(source);

        if (sourceIndex < 0)
        {
            return;
        }

        sourceCollection.RemoveAt(sourceIndex);

        if (ReferenceEquals(sourceCollection, targetCollection) && sourceIndex < insertIndex)
        {
            insertIndex--;
        }

        source.Parent = newParent;
        targetCollection.Insert(insertIndex, source);
        viewModel.SelectedComponent = source;
    }

    private static bool IsDescendant(ComponentViewModel candidate, ComponentViewModel ancestor)
    {
        for (var current = candidate.Parent; current is not null; current = current.Parent)
        {
            if (ReferenceEquals(current, ancestor))
            {
                return true;
            }
        }

        return false;
    }
}
