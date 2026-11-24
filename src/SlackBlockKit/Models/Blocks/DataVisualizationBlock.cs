using System.Text.Json.Serialization;
using SlackBlockKit.Models.Blocks.Charts;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents a data visualization block (<c>type: "data_visualization"</c>) that displays charts such as pie, bar, area, or line charts.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block">Slack Data Visualization Block Documentation</seealso>
public record DataVisualizationBlock : Block, IMessageBlock, IHomeBlock
{
    private const int MaxTitleLength = 50;

    public DataVisualizationBlock(string title, Chart chart, string? blockId = null)
    {
        Title = title;
        Chart = chart;
        BlockId = blockId;
    }

    public override string Type => "data_visualization";

    [JsonPropertyName("title")]
    public string Title
    {
        get;
        init => field = ThrowIfNullOrEmptyOrExceedsLength(value, MaxTitleLength);
    }

    public DataVisualizationBlock WithTitle(string title) => this with { Title = title };

    [JsonPropertyName("chart")]
    public Chart Chart
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public DataVisualizationBlock WithChart(Chart chart) => this with { Chart = chart };
}