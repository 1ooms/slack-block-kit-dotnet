using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit.Models.CompositionObjects;

/// <summary>
/// Represents an option in an overflow menu. Overflow menus only support <c>plain_text</c>,
/// but unlike other menus their options can have a URL.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/composition-objects/option-object">Slack Option Object Documentation</seealso>
public record OverflowOptionObject : OptionObject
{
    private const int MaxUrlLength = 3000;

    [JsonConstructor]
    public OverflowOptionObject(PlainTextObject text, string value, PlainTextObject? description = null,
        string? url = null)
        : base(value)
    {
        Text = text;
        Description = description;
        Url = url;
    }

    public OverflowOptionObject(string text, string value, string? description = null, string? url = null)
        : this(new PlainTextObject(text), value, description != null ? new PlainTextObject(description) : null, url)
    {
    }

    [JsonPropertyName("text")]
    public PlainTextObject Text
    {
        get;
        init => field = ThrowIfNullOrExceedsLength(value, MaxTextLength);
    }

    public OverflowOptionObject WithText(PlainTextObject text) => this with { Text = text };

    [JsonPropertyName("description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PlainTextObject? Description
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxDescriptionLength);
    }

    public OverflowOptionObject WithDescription(PlainTextObject? description)
    {
        return this with { Description = description };
    }

    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url
    {
        get;
        init => field = ThrowIfEmptyOrExceedsLength(value, MaxUrlLength);
    }

    public OverflowOptionObject WithUrl(string? url) => this with { Url = url };

    internal override TextObject OptionText => Text;

    internal override TextObject? OptionDescription => Description;
}