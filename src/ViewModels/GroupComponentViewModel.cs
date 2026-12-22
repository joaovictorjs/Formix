using Avalonia.Layout;
using CommunityToolkit.Mvvm.ComponentModel;
using Formix.Resources;

namespace Formix.ViewModels;

public partial class GroupComponentViewModel : ComponentViewModel
{
    public GroupComponentViewModel()
    {
        Name = Strings.CommandBar_Group;
        Children = [];
    }

    [ObservableProperty]
    public partial Orientation Orientation { get; set; } = Orientation.Vertical;

    [ObservableProperty]
    public partial double Spacing { get; set; }

    public override ComponentViewModel Clone()
    {
        var clone = new GroupComponentViewModel
        {
            Orientation = Orientation,
            Spacing = Spacing
        };
        CopyBasePropertiesTo(clone);

        if (Children is not null && clone.Children is not null)
        {
            foreach (var child in Children)
            {
                var childClone = child.Clone();
                childClone.Parent = clone;
                clone.Children.Add(childClone);
            }
        }

        return clone;
    }
}
