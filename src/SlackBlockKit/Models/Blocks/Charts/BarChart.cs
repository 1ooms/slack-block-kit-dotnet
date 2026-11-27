namespace SlackBlockKit.Models.Blocks.Charts;

/// <summary>
/// Represents a bar chart in a data visualization block.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block#bar">Slack Data Visualization Block Documentation</seealso>
public record BarChart : SeriesChart
{
    public BarChart(IReadOnlyList<ChartDataSeries> series, ChartAxisConfig axisConfig) : base(series, axisConfig)
    {
    }

    internal override SeriesChart CreateWith(ChartAxisConfig axisConfig,
        IReadOnlyList<ChartDataSeries> series)
    {
        return new BarChart(series, axisConfig);
    }

    public override string Type => "bar";
}