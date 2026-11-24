using SlackBlockKit.Models.CompositionObjects;

namespace SlackBlockKit;

/// <summary>
/// Fluent methods for properties declared on <see cref="OptionObject"/>, returning the concrete type.
/// </summary>
public static class OptionObjectExtensions
{
    public static T WithValue<T>(this T optionObject, string value) where T : OptionObject
    {
        return (T)((OptionObject)optionObject with { Value = value });
    }
}
