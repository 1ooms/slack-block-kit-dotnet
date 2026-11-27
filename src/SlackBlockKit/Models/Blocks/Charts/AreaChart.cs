namespace SlackBlockKit.Models.Blocks.Charts;

/// <summary>
/// Represents an area chart in a data visualization block.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block#area">Slack Data Visualization Block Documentation</seealso>
public record AreaChart : SeriesChart
{
    public AreaChart(IReadOnlyList<ChartDataSeries> series, ChartAxisConfig axisConfig) : base(series, axisConfig)
    {
    }

    internal override SeriesChart CreateWith(ChartAxisConfig axisConfig,
        IReadOnlyList<ChartDataSeries> series)
    {
        return new AreaChart(series, axisConfig);
    }

    public override string Type => "area";
}