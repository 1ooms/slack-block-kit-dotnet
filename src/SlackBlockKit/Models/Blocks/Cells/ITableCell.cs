using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Blocks.Cells;

/// <summary>
/// Represents a cell in a Slack Table block.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/table-block">Slack Table Block Reference</seealso>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(RawTextCell), "raw_text")]
[JsonDerivedType(typeof(RawNumberCell), "raw_number")]
[JsonDerivedType(typeof(RichTextBlock), "rich_text")]
public interface ITableCell
{
    [JsonIgnore] string Type { get; }
}