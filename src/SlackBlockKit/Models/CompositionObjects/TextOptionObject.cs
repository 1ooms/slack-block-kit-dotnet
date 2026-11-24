using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit.Models.CompositionObjects;

/// <summary>
/// Represents an option in a checkbox group or radio button group.
/// Its text and description can be <c>plain_text</c> or <c>mrkdwn</c>.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/composition-objects/option-object">Slack Option Object Documentation</seealso>
public record TextOptionObject : OptionObject
{
    [JsonConstructor]
    public TextOptionObject(TextObject text, string value, TextObject? description = null)
        : base(value)
    {
        Text = text;
        Description = description;
    }

    public TextOptionObject(string text, string value, string? description = null)
        : this(new PlainTextObject(text), value, description != null ? new PlainTextObject(description) : null)
    {
    }

    [JsonPropertyName("text")]
    public TextObject Text
    {
        get;
        init => field = ThrowIfNullOrExceedsLength(value, MaxTextLength);
    }

    public TextOptionObject WithText(TextObject text) => this with { Text = text };

    [JsonPropertyName("description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TextObject? Description
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxDescriptionLength);
    }

    public TextOptionObject WithDescription(TextObject? description) => this with { Description = description };

    internal override TextObject OptionText => Text;

    internal override TextObject? OptionDescription => Description;
}