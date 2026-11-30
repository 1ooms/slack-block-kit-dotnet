namespace SlackBlockKit.Tests.Models.Blocks;

public class LayoutItemTests
{
    [Fact]
    public void Constructor_SetsAllProperties()
    {
        var block = new SectionBlock("Text");

        var item = new LayoutItem(block, LayoutItemWidth.Wide, LayoutHorizontalAlignment.Center);

        Assert.Same(block, item.Block);
        Assert.Equal(LayoutItemWidth.Wide, item.Width);
        Assert.Equal(LayoutHorizontalAlignment.Center, item.HorizontalAlignment);
    }

    [Fact]
    public void Block_ThrowsWhenNull()
    {
        Assert.Throws<ArgumentNullException>(() => new LayoutItem(null!));
    }

    [Fact]
    public void Serialize_WritesAllFields()
    {
        var json = ToJson(new LayoutItem(new DividerBlock(), LayoutItemWidth.Narrow, LayoutHorizontalAlignment.Start));

        AssertProperties(json, "block", "width", "horizontal_alignment");
        Assert.Equal("divider", json.GetProperty("block").GetProperty("type").GetString());
    }

    [Fact]
    public void Serialize_OmitsNullFields()
    {
        AssertProperties(ToJson(new LayoutItem(new DividerBlock())), "block");
    }

    [Theory]
    [InlineData(LayoutItemWidth.Narrow, "narrow")]
    [InlineData(LayoutItemWidth.Standard, "standard")]
    [InlineData(LayoutItemWidth.Wide, "wide")]
    public void Width_SerializesAsSnakeCase(LayoutItemWidth width, string expected)
    {
        Assert.Equal(expected, ToJson(new LayoutItem(new DividerBlock(), width)).GetProperty("width").GetString());
    }

    [Theory]
    [InlineData(LayoutHorizontalAlignment.Start, "start")]
    [InlineData(LayoutHorizontalAlignment.Center, "center")]
    [InlineData(LayoutHorizontalAlignment.End, "end")]
    public void HorizontalAlignment_SerializesAsSnakeCase(LayoutHorizontalAlignment alignment, string expected)
    {
        var json = ToJson(new LayoutItem(new DividerBlock(), horizontalAlignment: alignment));

        Assert.Equal(expected, json.GetProperty("horizontal_alignment").GetString());
    }

    [Fact]
    public void RoundTrip_PreservesValues()
    {
        var item = new LayoutItem(new HeaderBlock("Title"), LayoutItemWidth.Wide, LayoutHorizontalAlignment.End);

        var copy = RoundTrip(item);

        Assert.Equal("Title", Assert.IsType<HeaderBlock>(copy.Block).Text.Text);
        Assert.Equal(LayoutItemWidth.Wide, copy.Width);
        Assert.Equal(LayoutHorizontalAlignment.End, copy.HorizontalAlignment);
    }

    [Fact]
    public void WithMethods_SetEveryProperty()
    {
        var block = new DividerBlock();

        var item = new LayoutItem(new SectionBlock("Old"))
            .WithBlock(block)
            .WithWidth(LayoutItemWidth.Narrow)
            .WithHorizontalAlignment(LayoutHorizontalAlignment.Center);

        Assert.Same(block, item.Block);
        Assert.Equal(LayoutItemWidth.Narrow, item.Width);
        Assert.Equal(LayoutHorizontalAlignment.Center, item.HorizontalAlignment);
    }
}
