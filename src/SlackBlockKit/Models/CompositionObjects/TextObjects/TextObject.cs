using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements;

namespace SlackBlockKit.Models.CompositionObjects.TextObjects;

/// <summary>
/// Base class representing a Slack Text composition object (<c>plain_text</c> or <c>mrkdwn</c>).
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/composition-objects/text-object">Slack Text Object Documentation</seealso>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(PlainTextObject), "plain_text")]
[JsonDerivedType(typeof(MarkdownTextObject), "mrkdwn")]
public abstract record TextObject : IContextElement
{
    private const int DefaultMaxLength = 3000;

    protected TextObject(string text, int maxLength = DefaultMaxLength)
    {
        MaxLength = maxLength;
        Text = text;
    }

    [JsonPropertyName("text")]
    public string Text
    {
        get;
        init => field = ThrowIfNullOrEmptyOrExceedsLength(value, MaxLength);
    }

    [JsonIgnore] private int MaxLength { get; }

    [JsonIgnore] public abstract string Type { get; }

    // Sealed so derived records don't replace it with the generated "MarkdownTextObject { ... }" format.
    public sealed override string ToString()
    {
        return Text;
    }
}