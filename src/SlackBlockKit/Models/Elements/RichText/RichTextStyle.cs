using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Elements.RichText;

/// <summary>
/// Defines formatting styles (bold, italic, strike, highlight, underline, unlink, code) for rich text elements.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/text-element">Slack Text Element Documentation</seealso>
public record RichTextStyle
{
    public RichTextStyle(
        bool? bold = null,
        bool? italic = null,
        bool? strike = null,
        bool? highlight = null,
        bool? clientHighlight = null,
        bool? underline = null,
        bool? unlink = null,
        bool? code = null)
    {
        Bold = bold;
        Italic = italic;
        Strike = strike;
        Highlight = highlight;
        ClientHighlight = clientHighlight;
        Underline = underline;
        Unlink = unlink;
        Code = code;
    }

    [JsonPropertyName("bold")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Bold { get; init; }

    public RichTextStyle WithBold(bool? bold = true) => this with { Bold = bold };

    [JsonPropertyName("italic")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Italic { get; init; }

    public RichTextStyle WithItalic(bool? italic = true) => this with { Italic = italic };

    [JsonPropertyName("strike")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Strike { get; init; }

    public RichTextStyle WithStrike(bool? strike = true) => this with { Strike = strike };

    [JsonPropertyName("highlight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Highlight { get; init; }

    public RichTextStyle WithHighlight(bool? highlight = true) => this with { Highlight = highlight };

    [JsonPropertyName("client_highlight")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ClientHighlight { get; init; }

    public RichTextStyle WithClientHighlight(bool? clientHighlight = true)
    {
        return this with { ClientHighlight = clientHighlight };
    }

    [JsonPropertyName("underline")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Underline { get; init; }

    public RichTextStyle WithUnderline(bool? underline = true) => this with { Underline = underline };

    [JsonPropertyName("unlink")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Unlink { get; init; }

    public RichTextStyle WithUnlink(bool? unlink = true) => this with { Unlink = unlink };

    [JsonPropertyName("code")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Code { get; init; }

    public RichTextStyle WithCode(bool? code = true) => this with { Code = code };
}