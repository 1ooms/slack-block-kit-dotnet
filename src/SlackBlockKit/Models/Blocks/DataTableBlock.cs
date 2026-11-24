using System.Text.Json.Serialization;
using SlackBlockKit.Models.Blocks.Cells;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents a data table block (<c>type: "data_table"</c>) that displays paginated tabular data with interactive column and row features.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-table-block">Slack Data Table Block Documentation</seealso>
public record DataTableBlock : Block, IMessageBlock, IHomeBlock
{
    private const int MaxRows = 201;
    private const int MaxColumns = 20;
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

    public DataTableBlock WithCaption(string caption) => this with { Caption = caption };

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

            field = value;
        }
    }

    public DataTableBlock WithRows(IEnumerable<IReadOnlyList<IDataTableCell>?> rows)
    {
        return this with { Rows = rows.WhereNotNull() };
    }

    public DataTableBlock WithRows(params IReadOnlyList<IDataTableCell>?[] rows)
    {
        return WithRows((IEnumerable<IReadOnlyList<IDataTableCell>?>)rows);
    }

    [JsonPropertyName("page_size")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? PageSize
    {
        get;
        init => field = ThrowIfNotBetween(value, MinPageSize, MaxPageSize);
    }

    public DataTableBlock WithPageSize(int? pageSize) => this with { PageSize = pageSize };

    [JsonPropertyName("row_header_column_index")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? RowHeaderColumnIndex
    {
        get;
        init => field = ThrowIfNotBetween(value, MinRowHeaderColumnIndex, MaxRowHeaderColumnIndex);
    }

    public DataTableBlock WithRowHeaderColumnIndex(int? rowHeaderColumnIndex)
    {
        return this with { RowHeaderColumnIndex = rowHeaderColumnIndex };
    }
}