using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements.RichText;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a canvas message unfurl element that renders as an inline preview of a message inside a canvas.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/canvas-message-unfurl-element">Slack Canvas Message Unfurl Element Documentation</seealso>
public record CanvasMessageUnfurlElement : Element, IRichTextSubElement
{
    public CanvasMessageUnfurlElement(
        string rootMessageTs,
        string rootMessageChannel,
        RichTextStyle? style = null)
    {
        RootMessageTs = rootMessageTs;
        RootMessageChannel = rootMessageChannel;
        Style = style;
    }

    [JsonPropertyName("root_message_ts")]
    public string RootMessageTs
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    [JsonPropertyName("root_message_channel")]
    public string RootMessageChannel
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextStyle? Style { get; init; }

    public override string Type => "canvas_message_unfurl";
}