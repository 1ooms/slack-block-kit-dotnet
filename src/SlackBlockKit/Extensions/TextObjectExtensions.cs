using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit;

/// <summary>
/// Fluent methods for properties declared on <see cref="TextObject"/>, returning the concrete type.
/// </summary>
public static class TextObjectExtensions
{
    public static T WithText<T>(this T textObject, string text) where T : TextObject
    {
        return (T)((TextObject)textObject with { Text = text });
    }
}
