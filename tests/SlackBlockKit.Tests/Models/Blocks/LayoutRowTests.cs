namespace SlackBlockKit.Tests.Models.Blocks;

public class LayoutRowTests
{
    private static DataVisualizationBlock Chart() => new("Sales", new PieChart([new ChartSegment("A", 1)]));

    private static CarouselBlock Carousel() => new([new CardBlock(title: new PlainTextObject("Card"))]);

    private static DataTableBlock DataTable() => new("Caption", [[new RawTextCell("a")]]);

    private static LayoutItem Item(LayoutItemWidth? width = null) => new(new DividerBlock(), width);

    [Fact]
    public void Constructor_SetsItems()
    {
        List<LayoutItem> items = [Item(), Item()];

        Assert.Equal(items, new LayoutRow(items).Items);
    }

    [Fact]
    public void ParamsConstructor_SetsItems()
    {
        var item = Item();

        Assert.Same(item, Assert.Single(new LayoutRow(item).Items));
    }

    [Fact]
    public void Serialize_WritesOnlyItems()
    {
        var json = ToJson(new LayoutRow(Item()));

        AssertProperties(json, "items");
        Assert.Equal("divider", json.GetProperty("items")[0].GetProperty("block").GetProperty("type").GetString());
    }

    [Fact]
    public void RoundTrip_PreservesItems()
    {
        var row = new LayoutRow(new LayoutItem(new SectionBlock("A"), LayoutItemWidth.Wide), Item());

        var copy = RoundTrip(row);

        Assert.Equal(2, copy.Items.Count);
        Assert.IsType<SectionBlock>(copy.Items[0].Block);
        Assert.Equal(LayoutItemWidth.Wide, copy.Items[0].Width);
    }

    [Fact]
    public void Items_ThrowsWhenNullOrEmpty()
    {
        Assert.Throws<ArgumentNullException>(() => new LayoutRow((IReadOnlyList<LayoutItem>)null!));
        Assert.Throws<ArgumentException>(() => new LayoutRow());
    }

    [Fact]
    public void Items_AllowsUpTo3()
    {
        Assert.Equal(3, new LayoutRow(Item(), Item(), Item()).Items.Count);

        var exception = Assert.Throws<ArgumentException>(() => new LayoutRow(Item(), Item(), Item(), Item()));
        Assert.Equal("Items", exception.ParamName);
    }

    public static TheoryData<ILayoutChildBlock, ILayoutChildBlock> WideBlockPairs => new()
    {
        { Carousel(), Carousel() },
        { Carousel(), DataTable() },
        { DataTable(), DataTable() },
        { Chart(), Carousel() },
        { Chart(), DataTable() },
        { Chart(), Chart() }
    };

    [Theory]
    [MemberData(nameof(WideBlockPairs))]
    public void Items_ThrowsWhenCarouselDataTableOrDataVisualizationShareARow(ILayoutChildBlock first,
        ILayoutChildBlock second)
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            new LayoutRow(new LayoutItem(first, LayoutItemWidth.Wide), new LayoutItem(second, LayoutItemWidth.Wide)));
        Assert.Equal("Items", exception.ParamName);
    }

    [Fact]
    public void Items_AllowsCarouselOrDataTableNextToOtherBlocks()
    {
        Assert.NotNull(new LayoutRow(new LayoutItem(Carousel()), Item(), Item()));
        Assert.NotNull(new LayoutRow(new LayoutItem(DataTable()), Item(), Item()));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(LayoutItemWidth.Narrow)]
    [InlineData(LayoutItemWidth.Wide)]
    public void Items_AllowsDataVisualizationAlone(LayoutItemWidth? width)
    {
        Assert.NotNull(new LayoutRow(new LayoutItem(Chart(), width)));
    }

    [Theory]
    // chart width, other item widths: the chart must get more than half (narrow 1, standard 2, wide 3).
    [InlineData(LayoutItemWidth.Standard, new[] { LayoutItemWidth.Narrow }, true)]
    [InlineData(LayoutItemWidth.Wide, new[] { LayoutItemWidth.Standard }, true)]
    [InlineData(LayoutItemWidth.Wide, new[] { LayoutItemWidth.Narrow, LayoutItemWidth.Narrow }, true)]
    [InlineData(LayoutItemWidth.Standard, new[] { LayoutItemWidth.Standard }, false)]
    [InlineData(LayoutItemWidth.Narrow, new[] { LayoutItemWidth.Narrow }, false)]
    [InlineData(LayoutItemWidth.Wide, new[] { LayoutItemWidth.Wide }, false)]
    [InlineData(LayoutItemWidth.Standard, new[] { LayoutItemWidth.Narrow, LayoutItemWidth.Narrow }, false)]
    [InlineData(LayoutItemWidth.Wide, new[] { LayoutItemWidth.Standard, LayoutItemWidth.Standard }, false)]
    public void Items_RequiresDataVisualizationToGetMoreThanHalfOfTheRow(LayoutItemWidth chartWidth,
        LayoutItemWidth[] otherWidths, bool allowed)
    {
        LayoutItem[] items = [new(Chart(), chartWidth), .. otherWidths.Select(width => Item(width))];

        if (allowed)
            Assert.NotNull(new LayoutRow(items));
        else
            Assert.Equal("Items", Assert.Throws<ArgumentException>(() => new LayoutRow(items)).ParamName);
    }

    [Fact]
    public void Items_TreatsUnsetWidthAsStandard()
    {
        Assert.Throws<ArgumentException>(() => new LayoutRow(new LayoutItem(Chart()), Item()));
        Assert.NotNull(new LayoutRow(new LayoutItem(Chart()), Item(LayoutItemWidth.Narrow)));
    }

    [Fact]
    public void WithItems_SetsItemsAndSkipsNulls()
    {
        var item = Item();

        Assert.Same(item, Assert.Single(new LayoutRow(Item()).WithItems(item, null).Items));
        Assert.Same(item, Assert.Single(new LayoutRow(Item()).WithItems(new List<LayoutItem?> { item, null }).Items));
    }

    [Fact]
    public void Add_AppendsItemsAndSkipsNulls()
    {
        Assert.Equal(2, new LayoutRow(Item()).Add(Item(), null).Items.Count);
    }

    [Fact]
    public void Add_ThrowsWhenTheChartWouldGetHalfOfTheRow()
    {
        var row = new LayoutRow(new LayoutItem(Chart()));

        Assert.Throws<ArgumentException>(() => row.Add(Item()));
    }
}
