using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents an alert block (<c>type: "alert"</c>) that displays a callout message with a specific severity level.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/alert-block">Slack Alert Block Documentation</seealso>
public record AlertBlock : Block, IModalBlock, IHomeBlock, ILayoutChildBlock
{
    private const int MaxTextLength = 200;

    [JsonConstructor]
    public AlertBlock(TextObject text, AlertLevel level = AlertLevel.Default, string? blockId = null)
    {
        Text = text;
        Level = level;
        BlockId = blockId;
    }

    public AlertBlock(string markdownText, AlertLevel level = AlertLevel.Default, string? blockId = null)
        : this(new MarkdownTextObject(markdownText), level, blockId)
    {
    }

    public override string Type => "alert";

    [JsonPropertyName("text")]
    public TextObject Text
    {
        get;
        init => field = ThrowIfNullOrExceedsLength(value, MaxTextLength);
    }

    public AlertBlock WithText(TextObject text) => this with { Text = text };

    [JsonPropertyName("level")] public AlertLevel Level { get; init; }

    public AlertBlock WithLevel(AlertLevel level) => this with { Level = level };
}

/// <summary>
/// Specifies the severity level of an alert block.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/alert-block#fields">Slack Alert Block Documentation</seealso>
public enum AlertLevel
{
    Default,
    Info,
    Warning,
    Error,
    Success
}