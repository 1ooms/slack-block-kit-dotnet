using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents a data table block (<c>type: "data_table"</c>) that displays paginated tabular data with interactive column and row features.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-table-block">Slack Data Table Block Documentation</seealso>
public record DataTableBlock : Block, IMessageBlock, IHomeBlock, ILayoutChildBlock
{
    private const int MaxRows = 201;
    private const int MaxColumns = 20;
    private const int MaxCharacters = 20000;
    private const int MinPageSize = 1;
    private const int MaxPageSize = 100;
    private const int MinRowHeaderColumnIndex = 0;
    private const int MaxRowHeaderColumnIndex = MaxColumns - 1;

    public DataTableBlock(
        string caption,
        IReadOnlyList<IReadOnlyList<IDataTableCell>> rows,
        int? pageSize = null,
        int? rowHeaderColumnIndex = null,
        string? blockId = null)
    {
        Caption = caption;
        Rows = rows;
        PageSize = pageSize;
        RowHeaderColumnIndex = rowHeaderColumnIndex;
        BlockId = blockId;
    }

    public override string Type => "data_table";

    [JsonPropertyName("caption")] public string Caption { get; init; }

    /// <remarks>
    /// All cells together, including the header row, can hold at most 20,000 characters, on every surface. Source:
    /// <see href="https://docs.slack.dev/reference/block-kit/blocks/data-table-block">Data table block</see>.
    /// </remarks>
    [JsonPropertyName("rows")]
    public IReadOnlyList<IReadOnlyList<IDataTableCell>> Rows
    {
        get;
        init
        {
            value = FreezeRows(value);
            ThrowIfNullOrEmptyOrExceedsCount(value, MaxRows);
            foreach (var row in value)
            {
                ThrowIfNullOrEmptyOrExceedsCount(row, MaxColumns);
            }

            foreach (var cell in value[0])
            {
                if (cell.GetType() != typeof(RawTextCell))
                {
                    throw new ArgumentException("First row (header) must only contain cells of type RawTextCell",
                        nameof(value));
                }
            }

            var characters = TableCells.CharacterCount(value);
            if (characters > MaxCharacters)
                throw new ArgumentException(
                    $"{nameof(Rows)} cannot contain more than {MaxCharacters} characters across all cells, but contains {characters}.",
                    nameof(Rows));

            field = value;
        }
    }

    [JsonPropertyName("page_size")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? PageSize
    {
        get;
        init => field = ThrowIfNotBetween(value, MinPageSize, MaxPageSize);
    }

    [JsonPropertyName("row_header_column_index")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? RowHeaderColumnIndex
    {
        get;
        init => field = ThrowIfNotBetween(value, MinRowHeaderColumnIndex, MaxRowHeaderColumnIndex);
    }

    public DataTableBlock WithCaption(string caption) => this with { Caption = caption };

    public DataTableBlock WithRows(IEnumerable<IReadOnlyList<IDataTableCell>?> rows)
    {
        return this with { Rows = rows.WhereNotNull() };
    }

    public DataTableBlock WithRows(params IReadOnlyList<IDataTableCell>?[] rows)
    {
        return WithRows((IEnumerable<IReadOnlyList<IDataTableCell>?>)rows);
    }

    public DataTableBlock WithPageSize(int? pageSize) => this with { PageSize = pageSize };

    public DataTableBlock WithRowHeaderColumnIndex(int? rowHeaderColumnIndex)
    {
        return this with { RowHeaderColumnIndex = rowHeaderColumnIndex };
    }
}