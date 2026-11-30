using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents a Slack Table block (<c>type: "table"</c>).
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/table-block">Slack Table Block Documentation</seealso>
public record TableBlock : Block, IMessageBlock, IHomeBlock,
    IContainerChildBlock, ILayoutChildBlock, ILayoutFallbackBlock
{
    private const int MaxRows = 100;
    private const int MaxColumns = 20;
    private const int MaxCharacters = 10000;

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
    /// All cells together can hold at most 10,000 characters, on every surface. Source:
    /// <see href="https://docs.slack.dev/reference/block-kit/blocks/table-block">Table block</see>.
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

            var characters = TableCells.CharacterCount(value);
            if (characters > MaxCharacters)
                throw new ArgumentException(
                    $"{nameof(Rows)} cannot contain more than {MaxCharacters} characters across all cells, but contains {characters}.",
                    nameof(Rows));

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

    public TableBlock WithRows(IEnumerable<IReadOnlyList<ITableCell>?> rows)
    {
        return this with { Rows = rows.WhereNotNull() };
    }

    public TableBlock WithRows(params IReadOnlyList<ITableCell>?[] rows)
    {
        return WithRows((IEnumerable<IReadOnlyList<ITableCell>?>)rows);
    }

    public TableBlock WithColumnSettings(IEnumerable<ColumnSetting?>? columnSettings)
    {
        return this with { ColumnSettings = columnSettings.WhereNotNull() };
    }

    public TableBlock WithColumnSettings(params ColumnSetting?[]? columnSettings)
    {
        return WithColumnSettings((IEnumerable<ColumnSetting?>?)columnSettings);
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

        public ColumnSetting WithAlign(ColumnAlignment? align) => this with { Align = align };

        public ColumnSetting WithIsWrapped(bool? isWrapped = true) => this with { IsWrapped = isWrapped };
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