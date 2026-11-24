using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Blocks.Charts;

/// <summary>
/// Represents a named series of numerical data points in a chart.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block#data-series">Slack Data Visualization Block Documentation</seealso>
public record ChartDataSeries
{
    private const int MaxNameLength = 20;
    private const int MaxDataPoints = 20;

    public ChartDataSeries(string name, IReadOnlyList<ChartDataPoint> data)
    {
        Name = name;
        Data = data;
    }

    [JsonPropertyName("name")]
    public string Name
    {
        get;
        init => field = ThrowIfNullOrEmptyOrExceedsLength(value, MaxNameLength);
    }

    [JsonPropertyName("data")]
    public IReadOnlyList<ChartDataPoint> Data
    {
        get;
        init => field = ThrowIfNullOrEmptyOrExceedsCount(Freeze(value), MaxDataPoints);
    }
}