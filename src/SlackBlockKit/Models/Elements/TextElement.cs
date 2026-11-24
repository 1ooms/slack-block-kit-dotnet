using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements.RichText;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a rich text text element that displays text, optionally with styling.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/text-element">Slack Text Element Documentation</seealso>
public record TextElement : Element, IRichTextPreformattedSubElement
{
    public TextElement(
        string text,
        RichTextStyle? style = null)
    {
        Text = text;
        Style = style;
    }

    [JsonPropertyName("text")]
    public string Text
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public TextElement WithText(string text) => this with { Text = text };

    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextStyle? Style { get; init; }

    public TextElement WithStyle(RichTextStyle? style) => this with { Style = style };

    public override string Type => "text";
}