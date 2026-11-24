using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.CompositionObjects.TextObjects;
using SlackBlockKit.Models.Elements.SelectMenu;

namespace SlackBlockKit;

/// <summary>
/// Fluent methods for properties declared on <see cref="SelectMenuBase"/>, returning the concrete type.
/// </summary>
public static class SelectMenuBaseExtensions
{
    public static T WithPlaceholder<T>(this T selectMenuBase, PlainTextObject? placeholder) where T : SelectMenuBase
    {
        return (T)((SelectMenuBase)selectMenuBase with { Placeholder = placeholder });
    }

    public static T WithConfirm<T>(this T selectMenuBase, ConfirmationDialogObject? confirm)
        where T : SelectMenuBase
    {
        return (T)((SelectMenuBase)selectMenuBase with { Confirm = confirm });
    }

    public static T WithFocusOnLoad<T>(this T selectMenuBase, bool? focusOnLoad = true) where T : SelectMenuBase
    {
        return (T)((SelectMenuBase)selectMenuBase with { FocusOnLoad = focusOnLoad });
    }

    public static T WithConfirm<T>(this T selectMenuBase, string title, string text, string confirm = "Confirm",
        string deny = "Cancel", ConfirmationDialogStyle? style = null) where T : SelectMenuBase
    {
        return selectMenuBase.WithConfirm(new ConfirmationDialogObject(title, text, confirm, deny, style));
    }
}
