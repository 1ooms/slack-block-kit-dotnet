namespace SlackBlockKit.Tests.Models.Surfaces;

public class MessageSurfaceTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        List<IMessageBlock> blocks = [new HeaderBlock("Header")];

        var message = new MessageSurface("Text", blocks, "123.456", true);

        Assert.Equal("Text", message.Text);
        Assert.Equal(blocks, message.Blocks);
        Assert.Equal("123.456", message.ThreadTs);
        Assert.True(message.Mrkdwn);
    }

    [Fact]
    public void ParamsConstructor_SetsBlocks()
    {
        var message = new MessageSurface(new HeaderBlock("Header"), new DividerBlock());

        Assert.Null(message.Text);
        Assert.Equal(2, message.Blocks!.Count);
    }

    [Fact]
    public void Serialize_WritesAllFields()
    {
        var json = ToJson(new MessageSurface("Hello", [new HeaderBlock("Header"), new SectionBlock("Text")],
            "123.456", false));

        AssertProperties(json, "text", "blocks", "thread_ts", "mrkdwn");
        Assert.Equal("Hello", json.GetProperty("text").GetString());
        Assert.Equal("header", json.GetProperty("blocks")[0].GetProperty("type").GetString());
        Assert.Equal("section", json.GetProperty("blocks")[1].GetProperty("type").GetString());
    }

    [Fact]
    public void Serialize_OmitsNullFieldsAndType()
    {
        AssertProperties(ToJson(new MessageSurface("Hello")), "text");
    }

    [Fact]
    public void Blocks_ThrowsWhenTooMany()
    {
        Assert.NotNull(new MessageSurface(blocks: (List<IMessageBlock>?)null));
        Assert.NotNull(
            new MessageSurface(blocks: Enumerable.Range(0, 50).Select(_ => (IMessageBlock)new DividerBlock())
                .ToList()));
        Assert.Throws<ArgumentException>(() =>
            new MessageSurface(blocks: Enumerable.Range(0, 51).Select(_ => (IMessageBlock)new DividerBlock())
                .ToList()));
    }

    [Fact]
    public void RoundTrip_PreservesValues()
    {
        var message = RoundTrip(new MessageSurface("Text", [new HeaderBlock("Header")], "123.456", true));

        Assert.Equal("Text", message.Text);
        Assert.Equal("Header", Assert.IsType<HeaderBlock>(Assert.Single(message.Blocks!)).Text.Text);
        Assert.Equal("123.456", message.ThreadTs);
        Assert.True(message.Mrkdwn);
    }

    [Fact]
    public void Add_AppendsBlockToMessageWithoutBlocks()
    {
        var original = new MessageSurface(text: "Text");

        var changed = original.Add(new DividerBlock());

        Assert.Null(original.Blocks);
        Assert.IsType<DividerBlock>(Assert.Single(changed.Blocks!));
        Assert.Equal("Text", changed.Text);
    }

    [Fact]
    public void Add_ThrowsWhenExceeding50Blocks()
    {
        var message = new MessageSurface(blocks: Enumerable.Range(0, 50).Select(_ => (IMessageBlock)new DividerBlock())
            .ToList());

        Assert.Throws<ArgumentException>(() => message.Add(new DividerBlock()));
    }

    [Fact]
    public void FluentChain_SerializesLikeConstructor()
    {
        var fluent = new MessageSurface(new HeaderBlock("Deploy"))
            .Add(new ActionsBlock(new ButtonElement("Approve", "approve").Primary()))
            .Add(new ActionsBlock(new ButtonElement("Logs", "logs").WithUrl("https://example.com/logs"))
                .WithBlockId("links"));
        var constructed = new MessageSurface(null, [
            new HeaderBlock("Deploy"),
            new ActionsBlock([new ButtonElement("Approve", "approve", style: ButtonStyle.Primary)]),
            new ActionsBlock([new ButtonElement(new PlainTextObject("Logs"), "logs", url: "https://example.com/logs")],
                "links")
        ]);

        Assert.Equal(SlackSerializer.Serialize(constructed), SlackSerializer.Serialize(fluent));
    }

    [Fact]
    public void FluentChain_SetsMessageSettings()
    {
        var message = new MessageSurface().WithText("Fallback").WithThreadTs("123.456").WithMrkdwn()
            .Add(new DividerBlock());

        Assert.Equal(("Fallback", "123.456"), (message.Text, message.ThreadTs));
        Assert.True(message.Mrkdwn);
        Assert.Single(message.Blocks!);
    }

    [Fact]
    public void ToJson_MatchesSlackSerializer()
    {
        var message = new MessageSurface().WithText("Fallback").Add(new DividerBlock());

        Assert.Equal(SlackSerializer.Serialize(message, indented: true), message.ToJson(indented: true));
    }

    [Fact]
    public void WithBlocksAndAdd_SkipNulls()
    {
        var message = new MessageSurface().WithBlocks(new HeaderBlock("A"), null).Add(null, new DividerBlock());

        Assert.Equal(2, message.Blocks!.Count);
    }

    [Fact]
    public void Blocks_CountsOnlyTopLevelBlocks()
    {
        var blocks = Enumerable.Range(0, 49).Select(_ => (IMessageBlock)new DividerBlock())
            .Append(Container(new DividerBlock(), new DividerBlock()))
            .ToList();

        Assert.Equal(50, new MessageSurface(blocks: blocks).Blocks!.Count);
    }

    [Fact]
    public void Blocks_ThrowsWhenMoreThanTwoDataVisualizationBlocks()
    {
        Assert.NotNull(new MessageSurface(Chart(), Chart()));
        var exception = Assert.Throws<ArgumentException>(() => new MessageSurface(Chart(), Chart(), Chart()));
        Assert.Equal("Blocks", exception.ParamName);
    }

    [Fact]
    public void Add_ThrowsWhenItExceedsTwoDataVisualizationBlocks()
    {
        var message = new MessageSurface().Add(Chart(), Chart());

        Assert.Throws<ArgumentException>(() => message.Add(Chart()));
    }

    [Fact]
    public void Blocks_ThrowsWhenTopLevelBlockIdsRepeat()
    {
        Assert.NotNull(new MessageSurface(new DividerBlock("a"), new DividerBlock("b"), new DividerBlock(),
            new DividerBlock()));
        Assert.Throws<ArgumentException>(() => new MessageSurface(new DividerBlock("a"), new DividerBlock("a")));
    }

    [Fact]
    public void Blocks_AllowsBlockIdRepeatedInsideContainer()
    {
        Assert.NotNull(new MessageSurface(new DividerBlock("a"), Container(new DividerBlock("a"))));
    }

    [Fact]
    public void Blocks_ThrowsWhenTableCellsExceed10000CharactersTogether()
    {
        Assert.NotNull(new MessageSurface(Table(5000), Container(Table(5000))));
        Assert.Throws<ArgumentException>(() => new MessageSurface(Table(5000), Container(Table(5001))));
    }

    [Fact]
    public void Blocks_CountsRichTextTableCells()
    {
        var richTextTable = new TableBlock([[RichTextBlockOf(Chars(5000))]]);

        Assert.NotNull(new MessageSurface(richTextTable, Table(5000)));
        Assert.Throws<ArgumentException>(() => new MessageSurface(richTextTable, Table(5001)));
    }

    [Fact]
    public void Blocks_ThrowsWhenDataTableCellsExceed20000CharactersTogether()
    {
        Assert.NotNull(new MessageSurface(DataTable(10000), DataTable(10000)));
        Assert.Throws<ArgumentException>(() => new MessageSurface(DataTable(10000), DataTable(10001)));
    }

    [Fact]
    public void Blocks_CountsTableAndDataTableCharactersSeparately()
    {
        Assert.NotNull(new MessageSurface(Table(10000), DataTable(20000)));
    }

    [Fact]
    public void Blocks_ThrowsWhenMarkdownExceeds12000CharactersTogether()
    {
        Assert.NotNull(new MessageSurface(new MarkdownBlock(Chars(6000)), new MarkdownBlock(Chars(6000))));
        Assert.Throws<ArgumentException>(() =>
            new MessageSurface(new MarkdownBlock(Chars(6000)), new MarkdownBlock(Chars(6001))));
    }

    [Fact]
    public void Blocks_ThrowsWhenLayoutHoldsBlockMessagesDontSupport()
    {
        Assert.NotNull(new MessageSurface(Layout(new SectionBlock("Text"), new FileBlock("ext_1"))));

        var exception = Assert.Throws<ArgumentException>(() => new MessageSurface(Layout(new AlertBlock("Careful"))));
        Assert.Equal("Blocks", exception.ParamName);
        Assert.Contains("alert block inside a layout block", exception.Message);
    }

    [Fact]
    public void Blocks_CountsDataVisualizationBlocksInsideLayouts()
    {
        Assert.NotNull(new MessageSurface(Chart(), Layout(Chart())));
        Assert.Throws<ArgumentException>(() => new MessageSurface(Chart(), Chart(), Layout(Chart())));
    }

    [Fact]
    public void Blocks_CountsTableCellsInsideLayouts()
    {
        Assert.NotNull(new MessageSurface(Table(5000), Layout(Table(5000))));
        Assert.Throws<ArgumentException>(() => new MessageSurface(Table(5000), Layout(Table(5001))));
    }

    [Fact]
    public void Blocks_DoesNotCountLayoutFallbackTowardsCharacterLimits()
    {
        var layout = Layout(new DividerBlock()).WithFallback(Table(5001));

        Assert.NotNull(new MessageSurface(Table(5000), layout));
    }

    private static DataVisualizationBlock Chart() => new("Sales", new PieChart([new ChartSegment("A", 1)]));

    private static TableBlock Table(int characters) => new([[new RawTextCell(Chars(characters))]]);

    private static DataTableBlock DataTable(int characters) => new("Caption", [[new RawTextCell(Chars(characters))]]);

    private static ContainerBlock Container(params IContainerChildBlock[] children) =>
        new(children, new PlainTextObject("Title"));

    private static LayoutBlock Layout(params ILayoutChildBlock[] blocks) =>
        new("Label", [new LayoutRow(blocks.Select(block => new LayoutItem(block)).ToList())]);
}