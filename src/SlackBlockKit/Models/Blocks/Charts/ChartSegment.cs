using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Blocks.Charts;

/// <summary>
/// Represents a data segment in a pie chart.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block#segment">Slack Data Visualization Block Documentation</seealso>
public record ChartSegment
{
    private const int MaxLabelLength = 20;

    public ChartSegment(string label, double value)
    {
        Label = label;
        Value = value;
    }

    [JsonPropertyName("label")]
    public string Label
    {
        get;
        init => field = ThrowIfNullOrEmptyOrExceedsLength(value, MaxLabelLength);
    }

    public ChartSegment WithLabel(string label) => this with { Label = label };

    /// <remarks>
    /// Must be zero or positive: a pie chart segment can't have a negative size (zero is allowed).
    /// </remarks>
    [JsonPropertyName("value")]
    public double Value
    {
        get;
        init
        {
            ThrowIfNegative(value);
            field = value;
        }
    }

    public ChartSegment WithValue(double value) => this with { Value = value };
}