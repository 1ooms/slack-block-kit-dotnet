using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements;

namespace SlackBlockKit.Models.Blocks.Cells;

/// <summary>
/// Represents an action cell within a data table block containing an interactive element.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-table-block#schema-action-cell">Slack Action Cell Documentation</seealso>
public record ActionCell : IDataTableCell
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

    public ActionCell WithElement(ButtonElement element) => this with { Element = element };

    [JsonPropertyName("fallback")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IActionCellFallbackObject? Fallback { get; init; }

    public ActionCell WithFallback(IActionCellFallbackObject? fallback) => this with { Fallback = fallback };

    [JsonIgnore] public string Type => "action_cell";
}