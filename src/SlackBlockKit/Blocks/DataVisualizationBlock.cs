using System.Text.Json.Serialization;

namespace SlackBlockKit.Blocks;

/// <summary>
/// Represents a data visualization block (<c>type: "data_visualization"</c>) that displays charts such as pie, bar, area, or line charts.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block">Slack Data Visualization Block Documentation</seealso>
public class DataVisualizationBlock : Block, IMessageBlock, IHomeBlock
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

    [JsonPropertyName("chart")]
    public Chart Chart
    {
        get;
        init => field = ThrowIfNull(value);
    }
}

/// <summary>
/// Defines a chart used within a data visualization block.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block">Slack Data Visualization Block Documentation</seealso>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(PieChart), "pie")]
[JsonDerivedType(typeof(BarChart), "bar")]
[JsonDerivedType(typeof(AreaChart), "area")]
[JsonDerivedType(typeof(LineChart), "line")]
public abstract class Chart
{
    [JsonIgnore] public abstract string Type { get; }
}

/// <summary>
/// Represents a pie chart in a data visualization block.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block#pie">Slack Data Visualization Block Documentation</seealso>
public class PieChart : Chart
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

    public override string Type => "pie";
}

/// <summary>
/// Base class for charts that plot one or more data series against categories (bar, area and line charts).
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block">Slack Data Visualization Block Documentation</seealso>
public abstract class SeriesChart : Chart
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

/// <summary>
/// Represents a bar chart in a data visualization block.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block#bar">Slack Data Visualization Block Documentation</seealso>
public class BarChart : SeriesChart
{
    public BarChart(IReadOnlyList<ChartDataSeries> series, ChartAxisConfig axisConfig) : base(series, axisConfig)
    {
    }

    public override string Type => "bar";
}

/// <summary>
/// Represents an area chart in a data visualization block.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block#area">Slack Data Visualization Block Documentation</seealso>
public class AreaChart : SeriesChart
{
    public AreaChart(IReadOnlyList<ChartDataSeries> series, ChartAxisConfig axisConfig) : base(series, axisConfig)
    {
    }

    public override string Type => "area";
}

/// <summary>
/// Represents a line chart in a data visualization block.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block#line">Slack Data Visualization Block Documentation</seealso>
public class LineChart : SeriesChart
{
    public LineChart(IReadOnlyList<ChartDataSeries> series, ChartAxisConfig axisConfig) : base(series, axisConfig)
    {
    }

    public override string Type => "line";
}

/// <summary>
/// Represents a data segment in a pie chart.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block#segment">Slack Data Visualization Block Documentation</seealso>
public class ChartSegment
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
}

/// <summary>
/// Represents a named series of numerical data points in a chart.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block#data-series">Slack Data Visualization Block Documentation</seealso>
public class ChartDataSeries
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

public class ChartDataPoint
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

    [JsonPropertyName("value")] public double Value { get; init; }
}

/// <summary>
/// Configures categories and axis titles for a chart.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block#axis-config">Slack Data Visualization Block Documentation</seealso>
public class ChartAxisConfig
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