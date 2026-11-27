namespace SlackBlockKit.Models.Blocks.Charts;

/// <summary>
/// Represents a line chart in a data visualization block.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block#line">Slack Data Visualization Block Documentation</seealso>
public record LineChart : SeriesChart
{
    public LineChart(IReadOnlyList<ChartDataSeries> series, ChartAxisConfig axisConfig) : base(series, axisConfig)
    {
    }

    internal override SeriesChart CreateWith(ChartAxisConfig axisConfig,
        IReadOnlyList<ChartDataSeries> series)
    {
        return new LineChart(series, axisConfig);
    }

    public override string Type => "line";
}