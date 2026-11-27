using SlackBlockKit.Models.Blocks.Charts;

namespace SlackBlockKit;

/// <summary>
/// Fluent methods for properties declared on <see cref="SeriesChart"/>, returning the concrete type.
/// </summary>
public static class SeriesChartExtensions
{
    public static T WithSeries<T>(this T seriesChart, IEnumerable<ChartDataSeries?> series) where T : SeriesChart
    {
        return (T)((SeriesChart)seriesChart with { Series = series.WhereNotNull() });
    }

    public static T WithSeries<T>(this T seriesChart, params ChartDataSeries?[] series) where T : SeriesChart
    {
        return seriesChart.WithSeries((IEnumerable<ChartDataSeries?>)series);
    }

    public static T WithAxisConfig<T>(this T seriesChart, ChartAxisConfig axisConfig) where T : SeriesChart
    {
        return (T)((SeriesChart)seriesChart with { AxisConfig = axisConfig });
    }

    public static T WithAxisConfigAndSeries<T>(this T seriesChart, ChartAxisConfig axisConfig,
        IEnumerable<ChartDataSeries?> series) where T : SeriesChart
    {
        return (T)seriesChart.CreateWith(axisConfig, series.WhereNotNull());
    }

    public static T WithAxisConfigAndSeries<T>(this T seriesChart, ChartAxisConfig axisConfig,
        params ChartDataSeries?[] series) where T : SeriesChart
    {
        return seriesChart.WithAxisConfigAndSeries(axisConfig, (IEnumerable<ChartDataSeries?>)series);
    }
}
