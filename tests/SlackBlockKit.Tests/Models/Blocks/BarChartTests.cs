namespace SlackBlockKit.Tests.Models.Blocks;

public class BarChartTests
{
    private static List<ChartDataSeries> Series() =>
        [new ChartDataSeries("2024", [new ChartDataPoint("Q1", 1), new ChartDataPoint("Q2", 2)])];

    [Fact]
    public void Constructor_SetsProperties()
    {
        var series = Series();
        var axis = new ChartAxisConfig(["Q1", "Q2"]);

        var chart = new BarChart(series, axis);

        Assert.Equal(series, chart.Series);
        Assert.Same(axis, chart.AxisConfig);
        Assert.Equal("bar", chart.Type);
    }

    [Fact]
    public void Serialize_AsChart_WritesAllFields()
    {
        var json = ToJson(new List<Chart>
            { new BarChart(Series(), new ChartAxisConfig(["Q1", "Q2"], "Quarter", "Sales")) })[0];

        AssertProperties(json, "type", "series", "axis_config");
        Assert.Equal("bar", json.GetProperty("type").GetString());
        Assert.Equal("2024", json.GetProperty("series")[0].GetProperty("name").GetString());
        Assert.Equal("Quarter", json.GetProperty("axis_config").GetProperty("x_label").GetString());
    }

    [Fact]
    public void Constructor_ThrowsWhenSeriesMissesACategory()
    {
        Assert.Throws<ArgumentException>(() => new BarChart(Series(), new ChartAxisConfig(["Q1", "Q2", "Q3"])));
    }

    [Fact]
    public void Constructor_ThrowsWhenDataPointHasNoCategory()
    {
        Assert.Throws<ArgumentException>(() => new BarChart(Series(), new ChartAxisConfig(["Q1"])));
    }

    [Fact]
    public void Constructor_ThrowsWhenSeriesHasDuplicateDataPoints()
    {
        var series = new List<ChartDataSeries>
        {
            new("A", [new ChartDataPoint("Q1", 1), new ChartDataPoint("Q1", 2)])
        };

        Assert.Throws<ArgumentException>(() => new BarChart(series, new ChartAxisConfig(["Q1"])));
    }

    [Fact]
    public void Constructor_ThrowsWhenCategoriesAreSpreadOverSeries()
    {
        var series = new List<ChartDataSeries>
        {
            new("A", [new ChartDataPoint("Q1", 1)]), new("B", [new ChartDataPoint("Q2", 2)])
        };

        Assert.Throws<ArgumentException>(() => new BarChart(series, new ChartAxisConfig(["Q1", "Q2"])));
    }

    [Fact]
    public void Constructor_AcceptsEverySeriesCoveringEveryCategory()
    {
        var series = new List<ChartDataSeries>
        {
            new("A", [new ChartDataPoint("Q1", 1), new ChartDataPoint("Q2", 2)]),
            new("B", [new ChartDataPoint("Q2", 3), new ChartDataPoint("Q1", 4)])
        };

        Assert.NotNull(new BarChart(series, new ChartAxisConfig(["Q1", "Q2"])));
    }

    [Fact]
    public void Series_ThrowsOnDuplicateNames()
    {
        var series = new List<ChartDataSeries>
        {
            new("A", [new ChartDataPoint("Q1", 1)]), new("A", [new ChartDataPoint("Q1", 2)])
        };

        Assert.Throws<ArgumentException>(() => new BarChart(series, new ChartAxisConfig(["Q1"])));
    }

    [Fact]
    public void Series_ThrowsWhenSameSeriesIsAddedTwice()
    {
        var a = new ChartDataSeries("A", [new ChartDataPoint("Q1", 1)]);

        Assert.Throws<ArgumentException>(() => new BarChart([a, a], new ChartAxisConfig(["Q1"])));
    }

    [Fact]
    public void Series_NamesAreCaseSensitive()
    {
        var series = new List<ChartDataSeries>
        {
            new("a", [new ChartDataPoint("Q1", 1)]), new("A", [new ChartDataPoint("Q1", 2)])
        };

        Assert.Equal(2, new BarChart(series, new ChartAxisConfig(["Q1"])).Series.Count);
    }

    [Fact]
    public void Series_ThrowsOnNullSeries()
    {
        Assert.Throws<ArgumentNullException>(() => new BarChart([null!], new ChartAxisConfig(["Q1"])));
    }

    [Fact]
    public void Series_AllowsBetween1And12Series()
    {
        var series = Enumerable.Range(0, 12)
            .Select(i => new ChartDataSeries($"S{i}", [new ChartDataPoint("Q1", i)]))
            .ToList();

        Assert.Equal(12, new BarChart(series, new ChartAxisConfig(["Q1"])).Series.Count);

        series.Add(new ChartDataSeries("S12", [new ChartDataPoint("Q1", 12)]));
        Assert.Throws<ArgumentException>(() => new BarChart(series, new ChartAxisConfig(["Q1"])));
        Assert.Throws<ArgumentException>(() => new BarChart([], new ChartAxisConfig(["Q1"])));
    }

    [Fact]
    public void Constructor_AcceptsMaximumOf20Categories()
    {
        var categories = Enumerable.Range(0, 20).Select(i => $"C{i}").ToList();
        var series = new List<ChartDataSeries>
        {
            new("A", categories.Select(c => new ChartDataPoint(c, 1)).ToList())
        };

        Assert.Equal(20, new BarChart(series, new ChartAxisConfig(categories)).AxisConfig.Categories.Count);
    }

    [Fact]
    public void RequiredProperties_ThrowWhenNull()
    {
        Assert.Throws<ArgumentNullException>(() => new BarChart(null!, new ChartAxisConfig(["Q1"])));
        Assert.Throws<ArgumentNullException>(() => new BarChart(Series(), null!));
    }

    [Fact]
    public void Initializer_RevalidatesCategories()
    {
        var axis = new ChartAxisConfig(["Q1", "Q2"]);

        Assert.Throws<ArgumentException>(() =>
            new BarChart(Series(), axis) { AxisConfig = new ChartAxisConfig(["Q1"]) });
        Assert.Throws<ArgumentException>(() =>
            new BarChart(Series(), axis) { AxisConfig = new ChartAxisConfig(["Q1", "Q2", "Q3"]) });
        Assert.Throws<ArgumentException>(() =>
            new BarChart(Series(), axis) { Series = [new ChartDataSeries("Other", [new ChartDataPoint("Q1", 1)])] });

        var chart = new BarChart(Series(), axis)
        {
            AxisConfig = new ChartAxisConfig(["Q2", "Q1"]),
            Series = [new ChartDataSeries("Other", [new ChartDataPoint("Q2", 5), new ChartDataPoint("Q1", 6)])]
        };

        Assert.Equal(["Q2", "Q1"], chart.AxisConfig.Categories);
        Assert.Equal("Other", chart.Series[0].Name);
    }
}