using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents a header block (<c>type: "header"</c>) that displays larger, bold plain-text heading for content.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/header-block">Slack Header Block Documentation</seealso>
public record HeaderBlock : Block, IMessageBlock, IModalBlock, IHomeBlock,
    IContainerChildBlock, ILayoutChildBlock, ILayoutFallbackBlock
{
    private const int MaxTextLength = 150;
    private const int MinLevel = 1;
    private const int MaxLevel = 4;

    [JsonConstructor]
    public HeaderBlock(PlainTextObject text, string? blockId = null, int? level = null)
    {
        Text = text;
        BlockId = blockId;
        Level = level;
    }

    public HeaderBlock(string text, string? blockId = null, int? level = null)
        : this(new PlainTextObject(text), blockId, level)
    {
    }

    public override string Type => "header";

    [JsonPropertyName("text")]
    public PlainTextObject Text
    {
        get;
        init => field = ThrowIfNullOrExceedsLength(value, MaxTextLength);
    }

    [JsonPropertyName("level")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Level
    {
        get;
        init => field = ThrowIfNotBetween(value, MinLevel, MaxLevel);
    }

    public HeaderBlock WithText(PlainTextObject text) => this with { Text = text };

    public HeaderBlock WithLevel(int? level) => this with { Level = level };
}