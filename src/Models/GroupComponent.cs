using System.Collections.Generic;

namespace Formix.Models;

public sealed record GroupComponent : Component
{
    public GroupOrientation Orientation { get; init; } = GroupOrientation.Vertical;
    public double Spacing { get; init; }
    public IReadOnlyList<Component> Children { get; init; } = [];
}
