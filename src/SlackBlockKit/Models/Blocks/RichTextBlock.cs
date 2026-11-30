using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents a rich text block (<c>type: "rich_text"</c>) used for formatted text, quotes, code blocks, and lists.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/rich-text-block">Slack Rich Text Block Documentation</seealso>
public record RichTextBlock : Block, IMessageBlock, IModalBlock, IHomeBlock, ITableCell, IDataTableCell,
    IContainerChildBlock, ILayoutChildBlock, ILayoutFallbackBlock
{
    public RichTextBlock(IReadOnlyList<RichTextElement> elements, string? blockId = null)
    {
        Elements = elements;
        BlockId = blockId;
    }

    [JsonPropertyName("elements")]
    public IReadOnlyList<RichTextElement> Elements
    {
        get;
        init => field = ThrowIfNull(Freeze(value));
    }

    public override string Type => "rich_text";

    public RichTextBlock WithElements(IEnumerable<RichTextElement?> elements)
    {
        return this with { Elements = elements.WhereNotNull() };
    }

    public RichTextBlock WithElements(params RichTextElement?[] elements)
    {
        return WithElements((IEnumerable<RichTextElement?>)elements);
    }

    public RichTextBlock Add(params RichTextElement?[] elements)
    {
        return this with { Elements = [.. Elements, .. elements.WhereNotNull()] };
    }
}