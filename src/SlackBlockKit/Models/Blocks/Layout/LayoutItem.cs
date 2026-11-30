using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// An item of a layout row (<see cref="LayoutRow.Items"/>) that holds one block.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/layout-block#layout-item">Slack Layout Block Documentation</seealso>
public record LayoutItem
{
    public LayoutItem(
        ILayoutChildBlock block,
        LayoutItemWidth? width = null,
        LayoutHorizontalAlignment? horizontalAlignment = null)
    {
        Block = block;
        Width = width;
        HorizontalAlignment = horizontalAlignment;
    }

    /// <remarks>
    /// A container here can't hold another layout, see <see cref="LayoutBlock.Rows"/>.
    /// </remarks>
    [JsonPropertyName("block")]
    public ILayoutChildBlock Block
    {
        get;
        init => field = ThrowIfNull(value);
    }

    /// <remarks>
    /// The share of the row's width, relative to the other items in the row. Slack uses
    /// <see cref="LayoutItemWidth.Standard"/> when it's not set.
    /// </remarks>
    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public LayoutItemWidth? Width { get; init; }

    /// <remarks>
    /// Follows the text direction, so <see cref="LayoutHorizontalAlignment.Start"/> is the right side in
    /// right-to-left languages. When it's not set, the block fills the item.
    /// </remarks>
    [JsonPropertyName("horizontal_alignment")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public LayoutHorizontalAlignment? HorizontalAlignment { get; init; }

    /// <summary>The weight Slack gives <see cref="Width"/> when dividing a row: narrow 1, standard 2, wide 3.</summary>
    internal int Weight => Width switch
    {
        LayoutItemWidth.Narrow => 1,
        LayoutItemWidth.Wide => 3,
        _ => 2
    };

    public LayoutItem WithBlock(ILayoutChildBlock block) => this with { Block = block };

    public LayoutItem WithWidth(LayoutItemWidth? width) => this with { Width = width };

    public LayoutItem WithHorizontalAlignment(LayoutHorizontalAlignment? horizontalAlignment)
    {
        return this with { HorizontalAlignment = horizontalAlignment };
    }
}

/// <summary>
/// Specifies the share of a layout row's width an item gets, relative to the other items in the row.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/layout-block#width-field">Slack Layout Block Documentation</seealso>
public enum LayoutItemWidth
{
    Narrow,
    Standard,
    Wide
}

/// <summary>
/// Specifies how a block is aligned inside its layout item. Follows the text direction.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/layout-block#horizontal-alignment">Slack Layout Block Documentation</seealso>
public enum LayoutHorizontalAlignment
{
    Start,
    Center,
    End
}
