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

    [JsonPropertyName("message_ts")]
    public string MessageTs
    {
        get;
        init => field = ThrowIfNull(value);
    }

    [JsonPropertyName("author_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AuthorId
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    [JsonPropertyName("thread_ts")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ThreadTs { get; init; }

    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextStyle? Style { get; init; }

    public override string Type => "message_mention";
}