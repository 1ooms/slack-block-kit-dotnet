using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Blocks.Charts;

/// <summary>
/// Base class for charts that plot one or more data series against categories (bar, area and line charts).
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block">Slack Data Visualization Block Documentation</seealso>
public abstract record SeriesChart : Chart
{
    private const int MaxSeries = 12;

    protected SeriesChart(IReadOnlyList<ChartDataSeries> series, ChartAxisConfig axisConfig)
    {
        Series = series;
        AxisConfig = axisConfig;
    }

    [JsonPropertyName("series")]
    public IReadOnlyList<ChartDataSeries> Series
    {
        get;
        init
        {
            value = Freeze(value);
            ThrowIfNullOrEmptyOrExceedsCount(value, MaxSeries);

            var names = new HashSet<string>();
            foreach (var series in value)
            {
                ThrowIfNull(series);
                if (!names.Add(series.Name))
                    throw new ArgumentException($"Series cannot contain series with duplicate name '{series.Name}'.",
                        nameof(Series));
            }

            ValidateCategories(value, AxisConfig);
            field = value;
        }
    }

    [JsonPropertyName("axis_config")]
    public ChartAxisConfig AxisConfig
    {
        get;
        init
        {
            ThrowIfNull(value);
            ValidateCategories(Series, value);
            field = value;
        }
    }

    /// <summary>
    /// Creates a chart of the same type with new series and axis config, checking them against each other rather than
    /// against this chart's current values.
    /// </summary>
    internal abstract SeriesChart CreateWith(ChartAxisConfig axisConfig,
        IReadOnlyList<ChartDataSeries> series);

    private static void ValidateCategories(IReadOnlyList<ChartDataSeries>? series, ChartAxisConfig? axisConfig)
    {
        // Skipped while the constructor is still assigning the first of the two properties.
        if (series == null || axisConfig == null) return;

        // Every series must have exactly one data point for every category.
        var categories = axisConfig.Categories.ToHashSet();

        foreach (var s in series)
        {
            var labels = new HashSet<string>();

            foreach (var point in s.Data)
            {
                if (!categories.Contains(point.Label))
                    throw new ArgumentException(
                        $"Data point '{point.Label}' in series '{s.Name}' does not match any category in AxisConfig.Categories.",
                        nameof(Series));

                if (!labels.Add(point.Label))
                    throw new ArgumentException(
                        $"Series '{s.Name}' has more than one data point for category '{point.Label}'.",
                        nameof(Series));
            }

            foreach (var category in categories)
                if (!labels.Contains(category))
                    throw new ArgumentException(
                        $"Series '{s.Name}' has no data point for category '{category}'.",
                        nameof(Series));
        }
    }
}