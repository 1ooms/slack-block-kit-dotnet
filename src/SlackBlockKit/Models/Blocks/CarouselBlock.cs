using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents a carousel block (<c>type: "carousel"</c>) that enables a horizontally scrollable sequence of card blocks.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/carousel-block">Slack Carousel Block Documentation</seealso>
public record CarouselBlock : Block, IMessageBlock, IHomeBlock, ILayoutChildBlock
{
    private const int MaxCards = 10;

    [JsonConstructor]
    public CarouselBlock(IReadOnlyList<CardBlock> elements, string? blockId = null)
    {
        Elements = elements;
        BlockId = blockId;
    }

    public CarouselBlock(params CardBlock[] elements)
        : this(elements.ToList())
    {
    }

    public override string Type => "carousel";

    [JsonPropertyName("elements")]
    public IReadOnlyList<CardBlock> Elements
    {
        get;
        init => field = ThrowIfNullOrEmptyOrExceedsCount(Freeze(value), MaxCards);
    }

    public CarouselBlock WithElements(IEnumerable<CardBlock?> elements)
    {
        return this with { Elements = elements.WhereNotNull() };
    }

    public CarouselBlock WithElements(params CardBlock?[] elements)
    {
        return WithElements((IEnumerable<CardBlock?>)elements);
    }

    public CarouselBlock Add(params CardBlock?[] cards)
    {
        return this with { Elements = [..Elements, ..cards.WhereNotNull()] };
    }
}