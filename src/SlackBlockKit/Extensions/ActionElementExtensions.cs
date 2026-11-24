using SlackBlockKit.Models.Elements;

namespace SlackBlockKit;

/// <summary>
/// Fluent methods for properties declared on <see cref="ActionElement"/>, returning the concrete element type.
/// </summary>
public static class ActionElementExtensions
{
    public static T WithActionId<T>(this T element, string? actionId) where T : ActionElement
    {
        // `with` on the base type clones the runtime type, so the cast back to T is safe.
        return (T)((ActionElement)element with { ActionId = actionId });
    }
}
