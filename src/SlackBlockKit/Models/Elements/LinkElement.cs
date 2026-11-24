using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements.RichText;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a link element that displays an inline hyperlink.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/link-element">Slack Link Element Documentation</seealso>
public record LinkElement : Element, IRichTextPreformattedSubElement
{
    public LinkElement(
        string url,
        string? text = null,
        bool? @unsafe = null,
        bool? fromLlm = null,
        bool? isSlackUrl = null,
        bool? truncated = null,
        RichTextStyle? style = null)
    {
        Url = url;
        Text = text;
        Unsafe = @unsafe;
        FromLlm = fromLlm;
        IsSlackUrl = isSlackUrl;
        Truncated = truncated;
        Style = style;
    }

    [JsonPropertyName("url")]
    public string Url
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    [JsonPropertyName("unsafe")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Unsafe { get; init; }

    [JsonPropertyName("from_llm")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FromLlm { get; init; }

    [JsonPropertyName("is_slack_url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsSlackUrl { get; init; }

    [JsonPropertyName("truncated")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Truncated { get; init; }

    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextStyle? Style { get; init; }

    public override string Type => "link";
}