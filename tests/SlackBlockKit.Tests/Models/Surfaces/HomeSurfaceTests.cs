namespace SlackBlockKit.Tests.Models.Surfaces;

public class HomeSurfaceTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        List<IHomeBlock> blocks = [new HeaderBlock("Header")];

        var home = new HomeSurface(blocks, "metadata", "callback", "external");

        Assert.Equal(blocks, home.Blocks);
        Assert.Equal("metadata", home.PrivateMetadata);
        Assert.Equal("callback", home.CallbackId);
        Assert.Equal("external", home.ExternalId);
        Assert.Equal("home", home.Type);
    }

    [Fact]
    public void ParamsConstructor_SetsBlocks()
    {
        var home = new HomeSurface(new HeaderBlock("Header"), new DividerBlock());

        Assert.Equal(2, home.Blocks.Count);
    }

    [Fact]
    public void Serialize_WritesAllFields()
    {
        var json = ToJson(new HomeSurface([new HeaderBlock("Header")], "metadata", "callback", "external"));

        AssertProperties(json, "type", "blocks", "private_metadata", "callback_id", "external_id");
        Assert.Equal("home", json.GetProperty("type").GetString());
        Assert.Equal("header", json.GetProperty("blocks")[0].GetProperty("type").GetString());
    }

    [Fact]
    public void Serialize_OmitsNullFields()
    {
        AssertProperties(ToJson(new HomeSurface()), "type", "blocks");
    }

    [Fact]
    public void Blocks_ThrowsWhenNullOrTooMany()
    {
        Assert.Throws<ArgumentNullException>(() => new HomeSurface((List<IHomeBlock>)null!));
        Assert.NotNull(new HomeSurface(Enumerable.Range(0, 100).Select(_ => (IHomeBlock)new DividerBlock()).ToList()));
        Assert.Throws<ArgumentException>(() =>
            new HomeSurface(Enumerable.Range(0, 101).Select(_ => (IHomeBlock)new DividerBlock()).ToList()));
    }

    [Fact]
    public void Identifiers_ThrowWhenTooLong()
    {
        Assert.NotNull(new HomeSurface([], Chars(3000), Chars(255)));
        Assert.Throws<ArgumentException>(() => new HomeSurface([], privateMetadata: Chars(3001)));
        Assert.Throws<ArgumentException>(() => new HomeSurface([], callbackId: Chars(256)));
    }

    [Fact]
    public void RoundTrip_PreservesValues()
    {
        var home = RoundTrip(new HomeSurface([new HeaderBlock("Header")], "metadata", "callback", "external"));

        Assert.Equal("Header", Assert.IsType<HeaderBlock>(Assert.Single(home.Blocks)).Text.Text);
        Assert.Equal("metadata", home.PrivateMetadata);
        Assert.Equal("callback", home.CallbackId);
        Assert.Equal("external", home.ExternalId);
    }

    [Fact]
    public void Deserialize_ReadsSlackPayloadWithTypeAfterOtherProperties()
    {
        const string json =
            """{"id":"V123","team_id":"T123","blocks":[{"type":"divider"}],"private_metadata":"metadata","type":"home"}""";

        var home = SlackSerializer.Deserialize<HomeSurface>(json)!;

        Assert.IsType<DividerBlock>(Assert.Single(home.Blocks));
        Assert.Equal("metadata", home.PrivateMetadata);
    }

    [Fact]
    public void FluentChain_AddsBlocks()
    {
        var home = new HomeSurface()
            .WithCallbackId("home")
            .Add(new HeaderBlock("Welcome"), new DividerBlock());

        Assert.Equal("home", home.CallbackId);
        Assert.Equal(2, home.Blocks.Count);
    }

    [Fact]
    public void ToJson_MatchesSlackSerializer()
    {
        var home = new HomeSurface(new HeaderBlock("Welcome"));

        Assert.Equal(SlackSerializer.Serialize(home), home.ToJson());
    }

    [Fact]
    public void Blocks_ThrowsWhenBlockIdsRepeat()
    {
        Assert.NotNull(new HomeSurface(new DividerBlock("a"), new DividerBlock("b")));
        var exception = Assert.Throws<ArgumentException>(() =>
            new HomeSurface(new DividerBlock("a"), new DividerBlock("a")));
        Assert.Equal("Blocks", exception.ParamName);
    }

    [Fact]
    public void Blocks_ThrowsWhenMoreThanOneElementFocusesOnLoad()
    {
        Assert.NotNull(new HomeSurface(Input("a", focus: true), Input("b")));
        Assert.Throws<ArgumentException>(() => new HomeSurface(Input("a", focus: true), Input("b", focus: true)));
    }

    [Fact]
    public void Blocks_CountsFocusOnLoadInsideContainers()
    {
        Assert.Throws<ArgumentException>(() =>
            new HomeSurface(Input("a", focus: true), Container(Input("b", focus: true))));
    }

    [Fact]
    public void Blocks_ThrowsWhenContainerHoldsBlockHomeTabsDontSupport()
    {
        Assert.NotNull(new HomeSurface(Container(new DividerBlock())));
        Assert.Throws<ArgumentException>(() => new HomeSurface(Container(new FileBlock("ext_1", "remote"))));
    }

    [Fact]
    public void Blocks_ThrowsWhenLayoutHoldsBlockHomeTabsDontSupport()
    {
        Assert.NotNull(new HomeSurface(Layout(new DividerBlock(), Container(new DividerBlock()))));

        var exception = Assert.Throws<ArgumentException>(() => new HomeSurface(Layout(new FileBlock("ext_1"))));
        Assert.Contains("file block inside a layout block", exception.Message);
    }

    [Fact]
    public void Blocks_ThrowsWhenContainerInsideLayoutHoldsBlockHomeTabsDontSupport()
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            new HomeSurface(Layout(Container(new FileBlock("ext_1")))));
        Assert.Contains("file block inside a container block", exception.Message);
    }

    [Fact]
    public void Blocks_AllowsMoreThanTwoDataVisualizationBlocks()
    {
        var chart = new DataVisualizationBlock("Sales", new PieChart([new ChartSegment("A", 1)]));

        Assert.Equal(3, new HomeSurface(chart, chart, chart).Blocks.Count);
    }

    private static InputBlock Input(string actionId, bool focus = false) =>
        new("Label", new PlainTextInputElement(actionId).WithFocusOnLoad(focus ? true : null));

    private static ContainerBlock Container(params IContainerChildBlock[] children) =>
        new(children, new PlainTextObject("Title"));

    private static LayoutBlock Layout(params ILayoutChildBlock[] blocks) =>
        new("Label", [new LayoutRow(blocks.Select(block => new LayoutItem(block)).ToList())]);

    [Fact]
    public void WithMethods_SetEveryProperty()
    {
        var block = new DividerBlock();

        var surface = new HomeSurface(new SectionBlock("Old"))
            .WithBlocks(block, null)
            .WithPrivateMetadata("metadata")
            .WithExternalId("external");

        Assert.Same(block, Assert.Single(surface.Blocks));
        Assert.Equal("metadata", surface.PrivateMetadata);
        Assert.Equal("external", surface.ExternalId);
    }

    [Fact]
    public void WithBlocks_Enumerable_SkipsNulls()
    {
        var block = new DividerBlock();

        var surface = new HomeSurface(new SectionBlock("Old")).WithBlocks(new List<IHomeBlock?> { block, null });

        Assert.Same(block, Assert.Single(surface.Blocks));
    }
}