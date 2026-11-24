using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Blocks.Cells;

/// <summary>
/// Represents a raw numeric cell in a Slack Table block (<c>type: "raw_number"</c>).
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-table-block/#schema-raw-number">Slack Raw Number Cell Reference</seealso>
/// <remarks>This type of cell seems to be currently broken in the Slack API (29/10/2026).</remarks>
public record RawNumberCell : ITableCell, IDataTableCell, IActionCellFallbackObject
{
    public RawNumberCell(double value, string text)
    {
        Value = value;
        Text = text;
    }

    [JsonPropertyName("value")] public double Value { get; init; }

    public RawNumberCell WithValue(double value) => this with { Value = value };

    [JsonPropertyName("text")]
    public string Text
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    public RawNumberCell WithText(string text) => this with { Text = text };

    [JsonIgnore] public string Type => "raw_number";
}