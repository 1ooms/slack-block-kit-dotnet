using System.Text.Json.Serialization;
using SlackBlockKit.Models.Blocks.Cells;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents a Slack Table block (<c>type: "table"</c>).
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/table-block">Slack Table Block Documentation</seealso>
public record TableBlock : Block, IMessageBlock, IHomeBlock
{
    private const int MaxRows = 100;
    private const int MaxColumns = 20;

    public TableBlock(IReadOnlyList<IReadOnlyList<ITableCell>> rows,
        IReadOnlyList<ColumnSetting>? columnSettings = null,
        string? blockId = null)
    {
        Rows = rows;
        ColumnSettings = columnSettings;
        BlockId = blockId;
    }

    public override string Type => "table";

    /// <remarks>
    /// Deliberately allowed to be empty: the Slack API accepts a table with zero rows.
    /// </remarks>
    [JsonPropertyName("rows")]
    public IReadOnlyList<IReadOnlyList<ITableCell>> Rows
    {
        get;
        init
        {
            value = FreezeRows(value);
            ThrowIfNullOrExceedsCount(value, MaxRows);
            foreach (var row in value)
            {
                ThrowIfNullOrEmptyOrExceedsCount(row, MaxColumns);
            }

            field = value;
        }
    }

    [JsonPropertyName("column_settings")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<ColumnSetting>? ColumnSettings
    {
        get;
        init => field = ThrowIfExceedsCount(Freeze(value), MaxColumns);
    }

    /// <summary>
    /// Configures column alignment and wrapping for a table block.
    /// </summary>
    /// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/table-block/#schema-for-column_settings">Slack Table Column Settings Reference</seealso>
    public record ColumnSetting
    {
        public ColumnSetting(ColumnAlignment? align = null, bool? isWrapped = null)
        {
            Align = align;
            IsWrapped = isWrapped;
        }

        [JsonPropertyName("align")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public ColumnAlignment? Align { get; init; }

        [JsonPropertyName("is_wrapped")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? IsWrapped { get; init; }
    }
}

/// <summary>
/// Specifies the horizontal alignment of a table column.
/// </summary>
public enum ColumnAlignment
{
    Left,
    Center,
    Right
}