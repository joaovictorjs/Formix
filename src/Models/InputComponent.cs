using System.Text.Json.Serialization;

namespace Formix.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(TextInputComponent), "textInput")]
[JsonDerivedType(typeof(DateInputComponent), "dateInput")]
[JsonDerivedType(typeof(ComboBoxComponent), "comboBox")]
[JsonDerivedType(typeof(CheckBoxComponent), "checkBox")]
public abstract record InputComponent : Component
{
    public string? Binding { get; init; }
}
