namespace SlackBlockKit.Tests;

public class SeriesChartExtensionsTests
{
    private static readonly ChartAxisConfig Axis = new(["Mon", "Tue"]);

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
