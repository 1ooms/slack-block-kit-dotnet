using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Blocks.Charts;

/// <summary>
/// Defines a chart used within a data visualization block.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block">Slack Data Visualization Block Documentation</seealso>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(PieChart), "pie")]
[JsonDerivedType(typeof(BarChart), "bar")]
[JsonDerivedType(typeof(AreaChart), "area")]
[JsonDerivedType(typeof(LineChart), "line")]
public abstract record Chart
{
    [JsonIgnore] public abstract string Type { get; }
}