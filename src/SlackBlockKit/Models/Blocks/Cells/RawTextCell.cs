using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Blocks.Cells;

/// <summary>
/// Represents a raw text cell in a Slack Table block (<c>type: "raw_text"</c>).
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-table-block/#schema-raw-text">Slack Raw Text Cell Reference</seealso>
public record RawTextCell : ITableCell, IDataTableCell, IActionCellFallbackObject
{
    public RawTextCell(string text)
    {
        Text = text;
    }

    [JsonPropertyName("text")]
    public string Text
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    public RawTextCell WithText(string text) => this with { Text = text };

    [JsonIgnore] public string Type => "raw_text";

    public static implicit operator RawTextCell(string text) => new(text);
}