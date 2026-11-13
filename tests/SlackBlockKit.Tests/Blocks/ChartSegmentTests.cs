namespace SlackBlockKit.Tests.Blocks;

public class ChartSegmentTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        var segment = new ChartSegment("Apples", 42.5);

        Assert.Equal("Apples", segment.Label);
        Assert.Equal(42.5, segment.Value);
    }

    [Fact]
    public void Serialize_WritesLabelAndValue()
    {
        var json = ToJson(new ChartSegment("Apples", 42.5));

        AssertProperties(json, "label", "value");
        Assert.Equal(42.5, json.GetProperty("value").GetDouble());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(0.001)]
    [InlineData(1_000_000)]
    public void Value_AcceptsZeroOrPositive(double value)
    {
        Assert.Equal(value, new ChartSegment("Apples", value).Value);
    }

    [Theory]
    [InlineData(-0.001)]
    [InlineData(-1)]
    [InlineData(double.NegativeInfinity)]
    [InlineData(double.NaN)]
    public void Value_ThrowsWhenNegativeOrNaN(double value)
    {
        Assert.Throws<ArgumentException>(() => new ChartSegment("Apples", value));
        Assert.Throws<ArgumentException>(() => new ChartSegment("Apples", 1).Value = value);
    }

    [Fact]
    public void Value_SetterKeepsOldValueWhenRejected()
    {
        var segment = new ChartSegment("Apples", 1);

        Assert.Throws<ArgumentException>(() => segment.Value = -1);
        Assert.Equal(1, segment.Value);
    }

    [Fact]
    public void Deserialize_ThrowsForNegativeValue()
    {
        Assert.Throws<ArgumentException>(() =>
            SlackSerializer.Deserialize<ChartSegment>("""{"label":"Apples","value":-1}"""));
    }
}