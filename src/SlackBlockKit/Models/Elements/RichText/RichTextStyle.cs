using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Elements.RichText;

/// <summary>
/// Defines formatting styles (bold, italic, strike, highlight, underline, unlink, code) for rich text elements.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/text-element">Slack Text Element Documentation</seealso>
public class RichTextStyle(
    bool? bold = null,
    bool? italic = null,
    bool? strike = null,
    bool? highlight = null,
    bool? clientHighlight = null,
    bool? underline = null,
    bool? unlink = null,
    bool? code = null)
{
    [JsonPropertyName("bold")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Bold { get; init; } = bold;

    [JsonPropertyName("italic")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Italic { get; init; } = italic;

    [JsonPropertyName("strike")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Strike { get; init; } = strike;

    [JsonPropertyName("highlight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Highlight { get; init; } = highlight;

    [JsonPropertyName("client_highlight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ClientHighlight { get; init; } = clientHighlight;

    [JsonPropertyName("underline")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Underline { get; init; } = underline;

    [JsonPropertyName("unlink")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Unlink { get; init; } = unlink;

    [JsonPropertyName("code")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Code { get; init; } = code;
}