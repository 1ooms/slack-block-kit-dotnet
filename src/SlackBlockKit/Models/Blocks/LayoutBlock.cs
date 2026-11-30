using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents a layout block (<c>type: "layout"</c>) that arranges other blocks in a grid of up to 5 rows with up to
/// 3 items each.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/layout-block">Slack Layout Block Documentation</seealso>
public record LayoutBlock : Block, IMessageBlock, IModalBlock, IHomeBlock, IContainerChildBlock
{
    private const int MaxLabelLength = 150;
    private const int MaxRows = 5;

    public LayoutBlock(
        string label,
        IReadOnlyList<LayoutRow> rows,
        bool? isLabelVisible = null,
        LayoutGridLines? gridLines = null,
        IReadOnlyList<ILayoutFallbackBlock>? fallback = null,
        string? blockId = null)
    {
        Label = label;
        Rows = rows;
        IsLabelVisible = isLabelVisible;
        GridLines = gridLines;
        Fallback = fallback;
        BlockId = blockId;
    }

    public override string Type => "layout";
    
    [JsonPropertyName("label")]
    public string Label
    {
        get;
        init => field = ThrowIfNullOrEmptyOrExceedsLength(value, MaxLabelLength);
    }
    
    [JsonPropertyName("rows")]
    public IReadOnlyList<LayoutRow> Rows
    {
        get;
        init
        {
            value = ThrowIfNullOrEmptyOrExceedsCount(Freeze(value), MaxRows);
            if (value.SelectMany(row => row.Items).Any(item => item.Block is ContainerBlock container &&
                                                                container.ChildBlocks.OfType<LayoutBlock>().Any()))
                throw new ArgumentException(
                    $"{nameof(Rows)} cannot contain a container that holds a layout block, because layouts and containers can only be nested two levels deep.",
                    nameof(Rows));

            field = value;
        }
    }

    [JsonPropertyName("is_label_visible")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsLabelVisible { get; init; }

    [JsonPropertyName("grid_lines")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public LayoutGridLines? GridLines { get; init; }


    [JsonPropertyName("fallback")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<ILayoutFallbackBlock>? Fallback
    {
        get;
        init => field = Freeze(value);
    }

    public LayoutBlock WithLabel(string label) => this with { Label = label };

    public LayoutBlock WithRows(IEnumerable<LayoutRow?> rows) => this with { Rows = rows.WhereNotNull() };

    public LayoutBlock WithRows(params LayoutRow?[] rows) => WithRows((IEnumerable<LayoutRow?>)rows);

    public LayoutBlock WithIsLabelVisible(bool? isLabelVisible = true) => this with { IsLabelVisible = isLabelVisible };

    public LayoutBlock WithGridLines(LayoutGridLines? gridLines) => this with { GridLines = gridLines };

    public LayoutBlock WithFallback(IEnumerable<ILayoutFallbackBlock?>? fallback)
    {
        return this with { Fallback = fallback.WhereNotNull() };
    }

    public LayoutBlock WithFallback(params ILayoutFallbackBlock?[]? fallback)
    {
        return WithFallback((IEnumerable<ILayoutFallbackBlock?>?)fallback);
    }

    /// <summary>Returns a copy with <paramref name="rows"/> appended to <see cref="Rows"/>, skipping <c>null</c> items.</summary>
    public LayoutBlock Add(params LayoutRow?[] rows)
    {
        return this with { Rows = [.. Rows, .. rows.WhereNotNull()] };
    }
}

/// <summary>
/// Marks a block as allowed inside a layout block (<see cref="LayoutItem.Block"/>).
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/layout-block#allowed-child-blocks">Slack Layout Block Documentation</seealso>
[JsonConverter(typeof(InterfaceBlockConverter<ILayoutChildBlock>))]
public interface ILayoutChildBlock;

/// <summary>
/// Marks a block as allowed in the fallback of a layout block (<see cref="LayoutBlock.Fallback"/>).
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/layout-block#fallback-behavior">Slack Layout Block Documentation</seealso>
[JsonConverter(typeof(InterfaceBlockConverter<ILayoutFallbackBlock>))]
public interface ILayoutFallbackBlock;

/// <summary>
/// Specifies which lines a layout block draws around and between its rows.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/layout-block#grid-lines">Slack Layout Block Documentation</seealso>
public enum LayoutGridLines
{
    None,
    Rows,
    Outer
}
