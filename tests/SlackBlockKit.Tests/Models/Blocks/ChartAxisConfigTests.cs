namespace SlackBlockKit.Tests.Models.Blocks;

public class ChartAxisConfigTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        var axis = new ChartAxisConfig(["Q1", "Q2"], "Quarter", "Revenue");

        Assert.Equal(["Q1", "Q2"], axis.Categories);
        Assert.Equal("Quarter", axis.XLabel);
        Assert.Equal("Revenue", axis.YLabel);
    }

    [Fact]
    public void Serialize_WritesAllFields()
    {
        var json = ToJson(new ChartAxisConfig(["Q1"], "Quarter", "Revenue"));

        AssertProperties(json, "categories", "x_label", "y_label");
    }

    [Fact]
    public void Serialize_OmitsNullTitles()
    {
        AssertProperties(ToJson(new ChartAxisConfig(["Q1"])), "categories");
    }

    [Fact]
    public void Categories_ThrowsWhenNullOrEmpty()
    {
        Assert.Throws<ArgumentNullException>(() => new ChartAxisConfig(null!));
        Assert.Throws<ArgumentException>(() => new ChartAxisConfig([]));
    }

    [Fact]
    public void Categories_ThrowsOnDuplicates()
    {
        Assert.Throws<ArgumentException>(() => new ChartAxisConfig(["Q1", "Q2", "Q1"]));
    }

    [Fact]
    public void Categories_AllowsUpTo20Categories()
    {
        var categories = Enumerable.Range(0, 20).Select(i => $"C{i}").ToList();

        Assert.Equal(20, new ChartAxisConfig(categories).Categories.Count);

        categories.Add("C20");
        Assert.Throws<ArgumentException>(() => new ChartAxisConfig(categories));
    }

    [Fact]
    public void Categories_ThrowsOnNullEmptyOrTooLongCategory()
    {
        Assert.Throws<ArgumentNullException>(() => new ChartAxisConfig(["Q1", null!]));
        Assert.Throws<ArgumentException>(() => new ChartAxisConfig(["Q1", ""]));
        Assert.NotNull(new ChartAxisConfig([Chars(20)]));
        Assert.Throws<ArgumentException>(() => new ChartAxisConfig([Chars(21)]));
    }

    [Fact]
    public void Categories_IsCaseSensitive()
    {
        Assert.Equal(["q1", "Q1"], new ChartAxisConfig(["q1", "Q1"]).Categories);
    }

    [Fact]
    public void Titles_AllowUpTo50Characters()
    {
        Assert.NotNull(new ChartAxisConfig(["Q1"], Chars(50), Chars(50)));
        Assert.Throws<ArgumentException>(() => new ChartAxisConfig(["Q1"], Chars(51)));
        Assert.Throws<ArgumentException>(() => new ChartAxisConfig(["Q1"], yLabel: Chars(51)));
    }

    [Fact]
    public void WithMethods_SetEveryProperty()
    {
        var config = new ChartAxisConfig(["Mon"]).WithCategories("Tue", null, "Wed").WithYLabel("Count");

        Assert.Equal(["Tue", "Wed"], config.Categories);
        Assert.Equal("Count", config.YLabel);
    }

    [Fact]
    public void WithCategories_Enumerable_SkipsNulls()
    {
        var config = new ChartAxisConfig(["Mon"]).WithCategories(new List<string?> { "Tue", null });

        Assert.Equal(["Tue"], config.Categories);
    }
}