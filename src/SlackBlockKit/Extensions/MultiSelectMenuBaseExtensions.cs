using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.CompositionObjects.TextObjects;
using SlackBlockKit.Models.Elements.MultiSelectMenu;

namespace SlackBlockKit;

/// <summary>
/// Fluent methods for properties declared on <see cref="MultiSelectMenuBase"/>, returning the concrete type.
/// </summary>
public static class MultiSelectMenuBaseExtensions
{
    public static T WithPlaceholder<T>(this T multiSelectMenuBase, PlainTextObject? placeholder)
        where T : MultiSelectMenuBase
    {
        return (T)((MultiSelectMenuBase)multiSelectMenuBase with { Placeholder = placeholder });
    }

    public static T WithMaxSelectedItems<T>(this T multiSelectMenuBase, int? maxSelectedItems)
        where T : MultiSelectMenuBase
    {
        return (T)((MultiSelectMenuBase)multiSelectMenuBase with { MaxSelectedItems = maxSelectedItems });
    }

    public static T WithConfirm<T>(this T multiSelectMenuBase, ConfirmationDialogObject? confirm)
        where T : MultiSelectMenuBase
    {
        return (T)((MultiSelectMenuBase)multiSelectMenuBase with { Confirm = confirm });
    }

    public static T WithConfirm<T>(this T multiSelectMenuBase, string title, string text,
        string confirm = "Confirm",
        string deny = "Cancel", ConfirmationDialogStyle? style = null) where T : MultiSelectMenuBase
    {
        return multiSelectMenuBase.WithConfirm(new ConfirmationDialogObject(title, text, confirm, deny, style));
    }
}
