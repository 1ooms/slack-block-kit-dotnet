using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Blocks.Charts;

public record ChartDataPoint
{
    private const int MaxLabelLength = 20;

    public ChartDataPoint(string label, double value)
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

    public ChartDataPoint WithLabel(string label) => this with { Label = label };

    [JsonPropertyName("value")] public double Value { get; init; }

    public ChartDataPoint WithValue(double value) => this with { Value = value };
}