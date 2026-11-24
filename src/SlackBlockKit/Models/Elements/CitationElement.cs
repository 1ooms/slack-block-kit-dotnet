using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements.RichText;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a citation element that renders as an AI citation referencing a file, external app, web page, message, or memory.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/citation-element">Slack Citation Element Documentation</seealso>
public record CitationElement : Element, IRichTextSubElement
{
    public CitationElement(
        string url,
        string text,
        int index,
        CitationDetails details,
        bool? fromLlm = null,
        bool? isSlackUrl = null)
    {
        Url = url;
        Text = text;
        Index = index;
        Details = details;
        FromLlm = fromLlm;
        IsSlackUrl = isSlackUrl;
    }

    [JsonPropertyName("url")]
    public string Url
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    public CitationElement WithUrl(string url) => this with { Url = url };

    [JsonPropertyName("text")]
    public string Text
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    public CitationElement WithText(string text) => this with { Text = text };

    /// <remarks>
    /// The Slack API accepts all integer values for this field, including negative values.
    /// </remarks>
    [JsonPropertyName("index")]
    public int Index { get; init; }

    public CitationElement WithIndex(int index) => this with { Index = index };

    [JsonPropertyName("details")]
    public CitationDetails Details
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public CitationElement WithDetails(CitationDetails details) => this with { Details = details };

    [JsonPropertyName("from_llm")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FromLlm { get; init; }

    public CitationElement WithFromLlm(bool? fromLlm = true) => this with { FromLlm = fromLlm };

    [JsonPropertyName("is_slack_url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsSlackUrl { get; init; }

    public CitationElement WithIsSlackUrl(bool? isSlackUrl = true) => this with { IsSlackUrl = isSlackUrl };

    public override string Type => "citation";
}