using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements.RichText;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a color element that displays a color swatch from a hex value.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/color-element">Slack Color Element Documentation</seealso>
public record ColorElement : Element, IRichTextSubElement
{
    public ColorElement(string value, RichTextStyle? style = null)
    {
        Value = value;
        Style = style;
    }

    [JsonPropertyName("value")]
    public string Value
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextStyle? Style { get; init; }

    public override string Type => "color";
}