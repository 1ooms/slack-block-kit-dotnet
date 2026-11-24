using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements.RichText;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a channel element that renders as a mention of a Slack channel.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/channel-element">Slack Channel Element Documentation</seealso>
public record ChannelElement : Element, IRichTextSubElement
{
    public ChannelElement(
        string channelId,
        string? tabId = null,
        RichTextStyle? style = null,
        bool? fromLlm = null)
    {
        ChannelId = channelId;
        TabId = tabId;
        Style = style;
        FromLlm = fromLlm;
    }

    [JsonPropertyName("channel_id")]
    public string ChannelId
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public ChannelElement WithChannelId(string channelId) => this with { ChannelId = channelId };

    [JsonPropertyName("tab_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TabId
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    public ChannelElement WithTabId(string? tabId) => this with { TabId = tabId };

    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextStyle? Style { get; init; }

    public ChannelElement WithStyle(RichTextStyle? style) => this with { Style = style };

    [JsonPropertyName("from_llm")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FromLlm { get; init; }

    public ChannelElement WithFromLlm(bool? fromLlm = true) => this with { FromLlm = fromLlm };

    public override string Type => "channel";
}