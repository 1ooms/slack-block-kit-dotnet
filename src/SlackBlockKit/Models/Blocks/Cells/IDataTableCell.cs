using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Blocks.Cells;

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