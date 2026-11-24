using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Blocks.Charts;

/// <summary>
/// Configures categories and axis titles for a chart.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block#axis-config">Slack Data Visualization Block Documentation</seealso>
public record ChartAxisConfig
{
    private const int MaxLabelLength = 50;
    private const int MaxCategoryLength = 20;
    private const int MaxCategories = 20;

    public ChartAxisConfig(IReadOnlyList<string> categories, string? xLabel = null, string? yLabel = null)
    {
        Categories = categories;
        XLabel = xLabel;
        YLabel = yLabel;
    }

    [JsonPropertyName("categories")]
    public IReadOnlyList<string> Categories
    {
        get;
        init
        {
            value = Freeze(value);
            ThrowIfNullOrEmptyOrExceedsCount(value, MaxCategories);

            var seen = new HashSet<string>();
            foreach (var category in value)
            {
                ThrowIfNullOrEmptyOrExceedsLength(category, MaxCategoryLength);
                if (!seen.Add(category))
                    throw new ArgumentException($"Categories cannot contain duplicate value '{category}'.",
                        nameof(Categories));
            }

            field = value;
        }
    }

    [JsonPropertyName("x_label")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? XLabel
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxLabelLength);
    }

    [JsonPropertyName("y_label")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? YLabel
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxLabelLength);
    }
}