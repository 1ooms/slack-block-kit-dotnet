using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Blocks.Cells;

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