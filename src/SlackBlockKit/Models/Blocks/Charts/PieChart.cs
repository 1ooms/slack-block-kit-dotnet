using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Blocks.Charts;

/// <summary>
/// Represents a pie chart in a data visualization block.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block#pie">Slack Data Visualization Block Documentation</seealso>
public record PieChart : Chart
{
    private const int MaxSegments = 12;

    public PieChart(IReadOnlyList<ChartSegment> segments)
    {
        Segments = segments;
    }

    [JsonPropertyName("segments")]
    public IReadOnlyList<ChartSegment> Segments
    {
        get;
        init => field = ThrowIfNullOrEmptyOrExceedsCount(Freeze(value), MaxSegments);
    }

    public PieChart WithSegments(IEnumerable<ChartSegment?> segments)
    {
        return this with { Segments = segments.WhereNotNull() };
    }

    public PieChart WithSegments(params ChartSegment?[] segments)
    {
        return WithSegments((IEnumerable<ChartSegment?>)segments);
    }

    public override string Type => "pie";

    public PieChart Add(params ChartSegment?[] segments)
    {
        return this with { Segments = [..Segments, ..segments.WhereNotNull()] };
    }
}