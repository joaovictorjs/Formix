using System.Linq;
using Formix.Models;
using Formix.ViewModels;

namespace Formix.Mappers;

public static class FormMapper
{
    public static WindowProps ToModel(WindowPropsViewModel viewModel) => new()
    {
        Title = viewModel.Title,
        Width = viewModel.Width,
        Height = viewModel.Height,
        Resizable = viewModel.Resizable
    };

    public static OutputProps ToModel(OutputPropsViewModel viewModel) => new()
    {
        Format = viewModel.Format,
        HtmlTemplate = viewModel.HtmlTemplate
    };

    public static ConnectionProps ToModel(ConnectionViewModel viewModel) => new()
    {
        Provider = viewModel.Provider,
        Host = viewModel.Host.Trim(),
        Port = viewModel.Port,
        Database = viewModel.Database.Trim(),
        Username = viewModel.KeepUsername ? viewModel.Username.Trim() : null,
        Password = viewModel.KeepPassword ? viewModel.Password : null
    };

    public static FormDefinition ToModel(FormBuilderViewModel viewModel) => new()
    {
        Window = ToModel(viewModel.WindowProps),
        Output = ToModel(viewModel.OutputProps),
        Connection = ToModel(viewModel.Connection),
        Query = viewModel.Query,
        Components = [.. viewModel.Components.Select(ComponentMapper.ToModel)]
    };

    public static WindowPropsViewModel ToViewModel(WindowProps? model)
    {
        var viewModel = new WindowPropsViewModel();
        Apply(viewModel, model ?? new WindowProps());
        return viewModel;
    }

    public static void Apply(WindowPropsViewModel viewModel, WindowProps model)
    {
        viewModel.Title = model.Title ?? "Formix";
        viewModel.Width = model.Width;
        viewModel.Height = model.Height;
        viewModel.Resizable = model.Resizable;
    }

    public static void Apply(OutputPropsViewModel viewModel, OutputProps model)
    {
        viewModel.Format = model.Format;
        viewModel.HtmlTemplate = model.HtmlTemplate ?? string.Empty;
    }

    public static void Apply(ConnectionViewModel viewModel, ConnectionProps model)
    {
        viewModel.Provider = model.Provider;
        viewModel.Host = model.Host ?? string.Empty;
        viewModel.Port = model.Port;
        viewModel.Database = model.Database ?? string.Empty;
        viewModel.Username = model.Username ?? string.Empty;
        viewModel.KeepUsername = model.Username is not null;
        viewModel.Password = model.Password ?? string.Empty;
        viewModel.KeepPassword = model.Password is not null;
    }

    public static void Apply(FormBuilderViewModel viewModel, FormDefinition model)
    {
        Apply(viewModel.WindowProps, model.Window ?? new WindowProps());
        Apply(viewModel.OutputProps, model.Output ?? new OutputProps());
        Apply(viewModel.Connection, model.Connection ?? new ConnectionProps());
        viewModel.Query = model.Query ?? string.Empty;

        viewModel.SelectedComponent = null;
        viewModel.Components.Clear();

        if (model.Components is not null)
        {
            foreach (var component in model.Components)
            {
                if (component is null)
                {
                    continue;
                }

                viewModel.Components.Add(ComponentMapper.ToViewModel(component));
            }
        }
    }
}
