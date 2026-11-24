using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements.RichText;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a message mention element that renders as a link to a Slack message.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/message-mention-element">Slack Message Mention Element Documentation</seealso>
public record MessageMentionElement : Element, IRichTextSubElement
{
    public MessageMentionElement(
        string channelId,
        string messageTs,
        string? authorId = null,
        string? threadTs = null,
        string? text = null,
        string? url = null,
        RichTextStyle? style = null)
    {
        ChannelId = channelId;
        MessageTs = messageTs;
        AuthorId = authorId;
        ThreadTs = threadTs;
        Text = text;
        Url = url;
        Style = style;
    }

    [JsonPropertyName("channel_id")]
    public string ChannelId
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public MessageMentionElement WithChannelId(string channelId) => this with { ChannelId = channelId };

    [JsonPropertyName("message_ts")]
    public string MessageTs
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public MessageMentionElement WithMessageTs(string messageTs) => this with { MessageTs = messageTs };

    [JsonPropertyName("author_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AuthorId
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    public MessageMentionElement WithAuthorId(string? authorId) => this with { AuthorId = authorId };

    [JsonPropertyName("thread_ts")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ThreadTs { get; init; }

    public MessageMentionElement WithThreadTs(string? threadTs) => this with { ThreadTs = threadTs };

    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    public MessageMentionElement WithText(string? text) => this with { Text = text };

    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    public MessageMentionElement WithUrl(string? url) => this with { Url = url };

    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextStyle? Style { get; init; }

    public MessageMentionElement WithStyle(RichTextStyle? style) => this with { Style = style };

    public override string Type => "message_mention";
}