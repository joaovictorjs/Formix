using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Formix.Mappers;
using Formix.Models;

namespace Formix.ViewModels;

public partial class RunnerViewModel(
    WindowPropsViewModel windowProps,
    ObservableCollection<ComponentViewModel> components) : ObservableObject
{
    public RunnerViewModel(FormDefinition form)
        : this(
            FormMapper.ToViewModel((form ?? throw new ArgumentNullException(nameof(form))).Window),
            ComponentMapper.ToViewModels(form.Components))
    {
    }

    public WindowPropsViewModel WindowProps { get; } = windowProps;

    public ObservableCollection<ComponentViewModel> Components { get; } = components;
}
