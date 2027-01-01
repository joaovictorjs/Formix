using System;
using System.Text.Json.Serialization;

namespace Formix.Models;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(TextComponent), "text")]
[JsonDerivedType(typeof(TextInputComponent), "textInput")]
[JsonDerivedType(typeof(DateInputComponent), "dateInput")]
[JsonDerivedType(typeof(ComboBoxComponent), "comboBox")]
[JsonDerivedType(typeof(CheckBoxComponent), "checkBox")]
[JsonDerivedType(typeof(GroupComponent), "group")]
public abstract record Component
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; init; } = string.Empty;
    public ComponentMargin Margin { get; init; } = ComponentMargin.Zero;
}
