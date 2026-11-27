namespace SlackBlockKit.Tests;

public class SeriesChartExtensionsTests
{
    private static readonly ChartAxisConfig Axis = new(["Mon", "Tue"]);

    [Fact]
    public void WithSeries_ReturnsCopyOfConcreteType()
    {
        var original = new LineChart([Series("Open", 1, 2)], Axis);

        LineChart changed = original.WithSeries(Series("Closed", 3, 4), null, Series("Open", 5, 6));

        Assert.Equal(["Open"], original.Series.Select(s => s.Name));
        Assert.Equal(["Closed", "Open"], changed.Series.Select(s => s.Name));
        Assert.Same(Axis, changed.AxisConfig);
    }

    [Fact]
    public void WithSeries_FromEnumerable_SkipsNulls()
    {
        IEnumerable<ChartDataSeries?> series = [Series("Open", 1, 2), null];

        BarChart changed = new BarChart([Series("Old", 0, 0)], Axis).WithSeries(series);

        Assert.Equal("Open", Assert.Single(changed.Series).Name);
    }

    [Fact]
    public void WithSeries_ThrowsWhenSeriesDontMatchTheCategories()
    {
        var chart = new AreaChart([Series("Open", 1, 2)], Axis);

        Assert.Throws<ArgumentException>(() =>
            chart.WithSeries(new ChartDataSeries("Open", [new ChartDataPoint("Wed", 1)])));
    }

    [Fact]
    public void WithAxisConfig_ReturnsCopyOfConcreteType()
    {
        var original = new LineChart([Series("Open", 1, 2)], Axis);
        var labelled = new ChartAxisConfig(["Mon", "Tue"], "Day", "Tickets");

        LineChart changed = original.WithAxisConfig(labelled);

        Assert.Same(Axis, original.AxisConfig);
        Assert.Equal(("Day", "Tickets"), (changed.AxisConfig.XLabel, changed.AxisConfig.YLabel));
    }

    [Fact]
    public void WithAxisConfig_ThrowsWhenCategoriesDontMatchTheSeries()
    {
        var chart = new LineChart([Series("Open", 1, 2)], Axis);

        Assert.Throws<ArgumentException>(() => chart.WithAxisConfig(new ChartAxisConfig(["Wed"])));
    }

    [Fact]
    public void WithAxisConfigAndSeries_ChangesTheCategories()
    {
        var original = new LineChart([Series("Open", 1, 2)], Axis);
        var weekend = new ChartAxisConfig(["Sat", "Sun"]);

        LineChart changed = original.WithAxisConfigAndSeries(weekend,
            new ChartDataSeries("Open", [new ChartDataPoint("Sat", 3), new ChartDataPoint("Sun", 4)]), null);

        Assert.Same(Axis, original.AxisConfig);
        Assert.Same(weekend, changed.AxisConfig);
        Assert.Equal(["Sat", "Sun"], Assert.Single(changed.Series).Data.Select(point => point.Label));
    }

    [Fact]
    public void WithAxisConfigAndSeries_KeepsTheChartType()
    {
        var weekend = new ChartAxisConfig(["Sat"]);
        ChartDataSeries[] series = [new("Open", [new ChartDataPoint("Sat", 1)])];

        Assert.IsType<BarChart>(new BarChart([Series("Open", 1, 2)], Axis).WithAxisConfigAndSeries(weekend, series));
        Assert.IsType<AreaChart>(new AreaChart([Series("Open", 1, 2)], Axis).WithAxisConfigAndSeries(weekend, series));
        Assert.IsType<LineChart>(new LineChart([Series("Open", 1, 2)], Axis).WithAxisConfigAndSeries(weekend, series));
    }

    [Fact]
    public void WithAxisConfigAndSeries_ThrowsWhenTheNewSeriesDontMatchTheNewCategories()
    {
        var chart = new LineChart([Series("Open", 1, 2)], Axis);

        Assert.Throws<ArgumentException>(() =>
            chart.WithAxisConfigAndSeries(new ChartAxisConfig(["Sat"]), Series("Open", 1, 2)));
    }

    private static ChartDataSeries Series(string name, double monday, double tuesday)
    {
        return new ChartDataSeries(name, [new ChartDataPoint("Mon", monday), new ChartDataPoint("Tue", tuesday)]);
    }
}
