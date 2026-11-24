using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements.RichText;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Specifies the color for a tag element.
/// </summary>
public enum TagColor
{
    Gray,
    Brown,
    Purple,
    Indigo,
    Blue,
    Green,
    Yellow,
    Orange,
    Red
}

/// <summary>
/// Represents a tag element that renders as a colored tag or pill.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/tag-element">Slack Tag Element Documentation</seealso>
public record TagElement : Element, IRichTextSubElement
{
    [JsonConstructor]
    public TagElement(
        string text,
        TagColor? color = null,
        RichTextStyle? style = null)
    {
        Text = text;
        Color = color;
        Style = style;
    }

    [JsonPropertyName("text")]
    public string Text
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public TagElement WithText(string text) => this with { Text = text };

    [JsonPropertyName("color")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TagColor? Color { get; init; }

    public TagElement WithColor(TagColor? color) => this with { Color = color };

    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextStyle? Style { get; init; }

    public TagElement WithStyle(RichTextStyle? style) => this with { Style = style };

    public override string Type => "tag";
}