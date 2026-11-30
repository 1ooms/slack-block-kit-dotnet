using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents a context block (<c>type: "context"</c>) that displays contextual information with small text and images.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/context-block">Slack Context Block Documentation</seealso>
public record ContextBlock : Block, IMessageBlock, IModalBlock, IHomeBlock,
    IContainerChildBlock, ILayoutChildBlock, ILayoutFallbackBlock
{
    private const int MaxElements = 10;

    [JsonConstructor]
    public ContextBlock(IReadOnlyList<IContextElement> elements, string? blockId = null)
    {
        Elements = elements;
        BlockId = blockId;
    }

    public ContextBlock(params IContextElement[] elements)
        : this(elements.ToList())
    {
    }

    public override string Type => "context";

    [JsonPropertyName("elements")]
    public IReadOnlyList<IContextElement> Elements
    {
        get;
        init => field = ThrowIfNullOrEmptyOrExceedsCount(Freeze(value), MaxElements);
    }

    public ContextBlock WithElements(IEnumerable<IContextElement?> elements)
    {
        return this with { Elements = elements.WhereNotNull() };
    }

    public ContextBlock WithElements(params IContextElement?[] elements)
    {
        return WithElements((IEnumerable<IContextElement?>)elements);
    }

    public ContextBlock Add(params IContextElement?[] elements)
    {
        return this with { Elements = [.. Elements, .. elements.WhereNotNull()] };
    }
}