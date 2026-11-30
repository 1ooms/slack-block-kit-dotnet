using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// A row of a layout block (<see cref="LayoutBlock.Rows"/>), whose items are shown side by side in order.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/layout-block#layout-row">Slack Layout Block Documentation</seealso>
public record LayoutRow
{
    private const int MaxItems = 3;

    [JsonConstructor]
    public LayoutRow(IReadOnlyList<LayoutItem> items)
    {
        Items = items;
    }

    public LayoutRow(params LayoutItem[] items) : this((IReadOnlyList<LayoutItem>)items)
    {
    }

    /// <remarks>
    /// <list type="bullet">
    /// <item>At most one carousel, data table or data visualization block per row.</item>
    /// <item>
    /// A data visualization block must get more than half of the row's width, e.g. a
    /// <see cref="LayoutItemWidth.Standard"/> chart next to a <see cref="LayoutItemWidth.Narrow"/> item.
    /// </item>
    /// </list>
    /// </remarks>
    [JsonPropertyName("items")]
    public IReadOnlyList<LayoutItem> Items
    {
        get;
        init
        {
            value = ThrowIfNullOrEmptyOrExceedsCount(Freeze(value), MaxItems);
            ThrowIfWideBlocksShareRow(value);
            ThrowIfDataVisualizationTooNarrow(value);
            field = value;
        }
    }

    public LayoutRow WithItems(IEnumerable<LayoutItem?> items) => this with { Items = items.WhereNotNull() };

    public LayoutRow WithItems(params LayoutItem?[] items) => WithItems((IEnumerable<LayoutItem?>)items);

    /// <summary>Returns a copy with <paramref name="items"/> appended to <see cref="Items"/>, skipping <c>null</c> items.</summary>
    public LayoutRow Add(params LayoutItem?[] items)
    {
        return this with { Items = [.. Items, .. items.WhereNotNull()] };
    }

    private static void ThrowIfWideBlocksShareRow(IReadOnlyList<LayoutItem> items)
    {
        var count = items.Count(item => item.Block is CarouselBlock or DataTableBlock or DataVisualizationBlock);
        if (count > 1)
            throw new ArgumentException(
                $"{nameof(Items)} cannot contain more than one carousel, data table or data visualization block.",
                nameof(Items));
    }

    private static void ThrowIfDataVisualizationTooNarrow(IReadOnlyList<LayoutItem> items)
    {
        var total = items.Sum(item => item.Weight);
        foreach (var item in items.Where(item => item.Block is DataVisualizationBlock))
        {
            if (item.Weight * 2 <= total)
                throw new ArgumentException(
                    $"{nameof(Items)} must give a data visualization block more than half of the row's width.",
                    nameof(Items));
        }
    }
}
