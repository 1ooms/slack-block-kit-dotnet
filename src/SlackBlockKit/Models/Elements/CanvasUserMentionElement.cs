using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements.RichText;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a canvas user mention element that renders as a user mention in canvas content.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/canvas-user-mention-element">Slack Canvas User Mention Element Documentation</seealso>
public record CanvasUserMentionElement : Element, IRichTextSubElement
{
    public CanvasUserMentionElement(
        string userId,
        string? threadId = null,
        RichTextStyle? style = null)
    {
        UserId = userId;
        ThreadId = threadId;
        Style = style;
    }

    [JsonPropertyName("user_id")]
    public string UserId
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    public CanvasUserMentionElement WithUserId(string userId) => this with { UserId = userId };

    [JsonPropertyName("thread_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ThreadId
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    public CanvasUserMentionElement WithThreadId(string? threadId) => this with { ThreadId = threadId };

    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextStyle? Style { get; init; }

    public CanvasUserMentionElement WithStyle(RichTextStyle? style) => this with { Style = style };

    public override string Type => "canvas_user_mention";
}