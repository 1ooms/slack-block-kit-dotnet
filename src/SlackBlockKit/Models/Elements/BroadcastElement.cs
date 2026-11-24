using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements.RichText;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Specifies the broadcast range for a broadcast mention element.
/// </summary>
public enum BroadcastRange
{
    Here,
    Channel,
    Everyone
}

/// <summary>
/// Represents a broadcast element that displays a broadcast mention such as @here, @channel, or @everyone.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/broadcast-element">Slack Broadcast Element Documentation</seealso>
public record BroadcastElement : Element, IRichTextSubElement
{
    [JsonConstructor]
    public BroadcastElement(BroadcastRange range, RichTextStyle? style = null)
    {
        Range = range;
        Style = style;
    }

    [JsonPropertyName("range")] public BroadcastRange Range { get; init; }

    public BroadcastElement WithRange(BroadcastRange range) => this with { Range = range };

    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextStyle? Style { get; init; }

    public BroadcastElement WithStyle(RichTextStyle? style) => this with { Style = style };

    public override string Type => "broadcast";
}