using System.Text.Json.Serialization;
using SlackBlockKit.Elements;

namespace SlackBlockKit.Blocks;

/// <summary>
/// Represents a data table block (<c>type: "data_table"</c>) that displays paginated tabular data with interactive column and row features.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-table-block">Slack Data Table Block Documentation</seealso>
public class DataTableBlock : Block, IMessageBlock, IHomeBlock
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
}

/// <summary>
/// Represents a cell in a Slack Data Table block.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-table-block">Slack Data Table Block Reference</seealso>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(RawTextCell), "raw_text")]
[JsonDerivedType(typeof(RawNumberCell), "raw_number")]
[JsonDerivedType(typeof(RichTextBlock), "rich_text")]
[JsonDerivedType(typeof(ActionCell), "action_cell")]
public interface IDataTableCell
{
    [JsonIgnore] string Type { get; }
}

/// <summary>
/// Represents an action cell within a data table block containing an interactive element.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-table-block#schema-action-cell">Slack Action Cell Documentation</seealso>
public class ActionCell : IDataTableCell
{
    public ActionCell(ButtonElement element, IActionCellFallbackObject? fallback = null)
    {
        Element = element;
        Fallback = fallback;
    }

    [JsonPropertyName("element")]
    public ButtonElement Element
    {
        get;
        init => field = ThrowIfNull(value);
    }

    [JsonPropertyName("fallback")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IActionCellFallbackObject? Fallback { get; init; }

    [JsonIgnore] public string Type => "action_cell";
}

/// <summary>
/// Represents the fallback object within an action cell within a data table block.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-table-block#schema-action-cell">Slack Action Cell Documentation</seealso>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(RawTextCell), "raw_text")]
[JsonDerivedType(typeof(RawNumberCell), "raw_number")]
public interface IActionCellFallbackObject
{
    [JsonIgnore] string Type { get; }
}