namespace SlackBlockKit.Tests.Models.Blocks;

public class ContainerBlockTests
{
    /// <summary>
    /// Which blocks a container accepts, following the supported child blocks on Slack's container block page.
    /// </summary>
    public static TheoryData<Type, bool> ChildAvailability => new()
    {
        { typeof(ActionsBlock), true },
        { typeof(AlertBlock), false },
        { typeof(CardBlock), false },
        { typeof(CarouselBlock), false },
        { typeof(ContainerBlock), false },
        { typeof(ContextActionsBlock), false },
        { typeof(ContextBlock), true },
        { typeof(DataTableBlock), false },
        { typeof(DataVisualizationBlock), false },
        { typeof(DividerBlock), true },
        { typeof(FileBlock), true },
        { typeof(HeaderBlock), true },
        { typeof(ImageBlock), true },
        { typeof(InputBlock), true },
        { typeof(LayoutBlock), true },
        { typeof(MarkdownBlock), false },
        { typeof(PlanBlock), false },
        { typeof(RichTextBlock), true },
        { typeof(SectionBlock), true },
        { typeof(TableBlock), true },
        { typeof(TaskCardBlock), false },
        { typeof(VideoBlock), true }
    };

    private static List<IContainerChildBlock> Children() => [new SectionBlock("Child")];

    [Fact]
    public void Constructor_SetsAllProperties()
    {
        var children = Children();
        var icon = Image();

        var block = new ContainerBlock(children, new PlainTextObject("Title"), null, new MarkdownTextObject("Sub"),
            "container_1", ContainerWidth.Wide, icon, true, false, true);

        Assert.Equal(children, block.ChildBlocks);
        Assert.Equal("Title", block.Title!.Text);
        Assert.Null(block.RichTextTitle);
        Assert.Equal("Sub", block.Subtitle!.Text);
        Assert.Equal("container_1", block.BlockId);
        Assert.Equal(ContainerWidth.Wide, block.Width);
        Assert.Same(icon, block.Icon);
        Assert.True(block.IsCollapsible);
        Assert.False(block.DefaultCollapsed);
        Assert.True(block.HasHeaderDivider);
        Assert.Equal("container", block.Type);
    }

    [Fact]
    public void Serialize_WritesAllFields()
    {
        var json = ToJson(new ContainerBlock([new SectionBlock("Child"), new DividerBlock()],
            new PlainTextObject("Title"), RichTextBlockOf("Rich"), new PlainTextObject("Sub"), "container_1",
            ContainerWidth.Full, Image(), true, true, false));

        AssertProperties(json, "type", "child_blocks", "title", "rich_text_title", "subtitle", "block_id", "width",
            "icon", "is_collapsible", "default_collapsed", "has_header_divider");
        Assert.Equal("container", json.GetProperty("type").GetString());
        Assert.Equal("full", json.GetProperty("width").GetString());
        Assert.Equal("rich_text", json.GetProperty("rich_text_title").GetProperty("type").GetString());
        Assert.Equal("image", json.GetProperty("icon").GetProperty("type").GetString());
        Assert.Equal(["section", "divider"],
            json.GetProperty("child_blocks").EnumerateArray().Select(b => b.GetProperty("type").GetString()));
    }

    [Fact]
    public void Serialize_OmitsNullFields()
    {
        AssertProperties(ToJson(new ContainerBlock(Children(), new PlainTextObject("Title"))), "type",
            "child_blocks", "title");
    }

    [Theory]
    [InlineData(ContainerWidth.Narrow, "narrow")]
    [InlineData(ContainerWidth.Standard, "standard")]
    [InlineData(ContainerWidth.Wide, "wide")]
    [InlineData(ContainerWidth.Full, "full")]
    public void Width_SerializesAsSnakeCase(ContainerWidth width, string expected)
    {
        var json = ToJson(new ContainerBlock(Children(), new PlainTextObject("T"), width: width));

        Assert.Equal(expected, json.GetProperty("width").GetString());
    }

    [Fact]
    public void Constructor_ThrowsWithoutAnyTitle()
    {
        Assert.Throws<ArgumentException>(() => new ContainerBlock(Children()));
    }

    [Fact]
    public void Constructor_AcceptsRichTextTitleAlone()
    {
        Assert.NotNull(new ContainerBlock(Children(), richTextTitle: RichTextBlockOf()));
    }

    [Fact]
    public void Constructor_AcceptsBothTitles()
    {
        var block = new ContainerBlock(Children(), new PlainTextObject("T"), RichTextBlockOf());

        Assert.NotNull(block.Title);
        Assert.NotNull(block.RichTextTitle);
    }

    [Fact]
    public void Initializer_ThrowsWhenNoTitleRemains()
    {
        Assert.Throws<ArgumentException>(() => new ContainerBlock(Children(), new PlainTextObject("T"))
            { Title = null });
        Assert.Throws<ArgumentException>(() =>
            new ContainerBlock(Children(), richTextTitle: RichTextBlockOf()) { RichTextTitle = null });
    }

    [Fact]
    public void Initializer_AllowsClearingOneTitleWhenTheOtherRemains()
    {
        var block = new ContainerBlock(Children(), new PlainTextObject("T"))
        {
            RichTextTitle = RichTextBlockOf(),
            Title = null
        };

        Assert.Null(block.Title);
        Assert.NotNull(block.RichTextTitle);
    }

    [Fact]
    public void Deserialize_RoundTripsEitherTitle()
    {
        var withTitle = SlackSerializer.Serialize(new ContainerBlock(Children(), new PlainTextObject("T")));
        var withRichTitle = SlackSerializer.Serialize(new ContainerBlock(Children(), richTextTitle: RichTextBlockOf()));

        Assert.Equal("T", SlackSerializer.Deserialize<ContainerBlock>(withTitle)!.Title!.Text);
        Assert.NotNull(SlackSerializer.Deserialize<ContainerBlock>(withRichTitle)!.RichTextTitle);
    }

    [Fact]
    public void ChildBlocks_ThrowsWhenNullOrEmpty()
    {
        var title = new PlainTextObject("T");

        Assert.Throws<ArgumentNullException>(() => new ContainerBlock(null!, title));
        Assert.Throws<ArgumentException>(() => new ContainerBlock([], title));
    }

    [Theory]
    [MemberData(nameof(ChildAvailability))]
    public void Block_ImplementsContainerChildInterfaceOnlyWhenSupported(Type block, bool allowed)
    {
        Assert.Equal(allowed, typeof(IContainerChildBlock).IsAssignableFrom(block));
    }

    [Fact]
    public void ChildAvailability_CoversEveryBlock()
    {
        var covered = ChildAvailability.Select(row => (Type)row[0]).ToHashSet();
        var blocks = typeof(Block).Assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } && type.IsSubclassOf(typeof(Block)));

        Assert.All(blocks, block => Assert.Contains(block, covered));
    }

    [Fact]
    public void Deserialize_ThrowsOnUnsupportedChildBlock()
    {
        var alert = SlackSerializer.Serialize(new AlertBlock("Alert"));
        Assert.IsType<AlertBlock>(SlackSerializer.Deserialize<Block>(alert));

        var json = $$"""{"type":"container","title":{"type":"plain_text","text":"T"},"child_blocks":[{{alert}}]}""";

        var exception = Assert.Throws<JsonException>(() => SlackSerializer.Deserialize<ContainerBlock>(json));
        Assert.Contains("IContainerChildBlock", exception.Message);
    }

    [Fact]
    public void Deserialize_ReadsSupportedChildBlocks()
    {
        var json = SlackSerializer.Serialize(new ContainerBlock([new SectionBlock("A"), new DividerBlock()],
            new PlainTextObject("T")));

        var block = SlackSerializer.Deserialize<ContainerBlock>(json)!;

        Assert.IsType<SectionBlock>(block.ChildBlocks[0]);
        Assert.IsType<DividerBlock>(block.ChildBlocks[1]);
    }

    [Fact]
    public void ChildBlocks_AllowsLayoutInsideContainer()
    {
        var layout = new LayoutBlock("Layout", [new LayoutRow(new LayoutItem(RichTextBlockOf()))]);

        Assert.IsType<LayoutBlock>(Assert.Single(new ContainerBlock([layout], new PlainTextObject("T")).ChildBlocks));
    }

    [Fact]
    public void ChildBlocks_ThrowsWhenLayoutHoldsAnotherContainer()
    {
        var inner = new ContainerBlock(Children(), new PlainTextObject("Inner"));
        var layout = new LayoutBlock("Layout", [new LayoutRow(new LayoutItem(inner))]);

        var exception = Assert.Throws<ArgumentException>(() =>
            new ContainerBlock([layout], new PlainTextObject("Outer")));
        Assert.Equal("ChildBlocks", exception.ParamName);
    }

    [Fact]
    public void ChildBlocks_AllowsUpTo10()
    {
        var children = Enumerable.Range(0, 10).Select(_ => (IContainerChildBlock)new DividerBlock()).ToList();

        Assert.Equal(10, new ContainerBlock(children, new PlainTextObject("T")).ChildBlocks.Count);

        children.Add(new DividerBlock());
        Assert.Throws<ArgumentException>(() => new ContainerBlock(children, new PlainTextObject("T")));
    }

    [Fact]
    public void TitleAndSubtitle_AllowUpTo150Characters()
    {
        Assert.NotNull(new ContainerBlock(Children(), new PlainTextObject(Chars(150)),
            subtitle: new PlainTextObject(Chars(150))));
        Assert.Throws<ArgumentException>(() => new ContainerBlock(Children(), new PlainTextObject(Chars(151))));
        Assert.Throws<ArgumentException>(() =>
            new ContainerBlock(Children(), new PlainTextObject("T"), subtitle: new PlainTextObject(Chars(151))));
    }

    [Fact]
    public void WithMethods_SetEveryProperty()
    {
        var title = new PlainTextObject("Title");
        var richTextTitle = RichTextBlockOf("Rich title");
        var subtitle = new PlainTextObject("Subtitle");
        var child = new DividerBlock();
        var icon = Image();

        var block = new ContainerBlock([new SectionBlock("Old")], new PlainTextObject("Old"))
            .WithTitle(title)
            .WithRichTextTitle(richTextTitle)
            .WithSubtitle(subtitle)
            .WithChildBlocks(child, null)
            .WithWidth(ContainerWidth.Wide)
            .WithIcon(icon)
            .WithIsCollapsible()
            .WithDefaultCollapsed()
            .WithHasHeaderDivider(false);

        Assert.Same(title, block.Title);
        Assert.Same(richTextTitle, block.RichTextTitle);
        Assert.Same(subtitle, block.Subtitle);
        Assert.Same(child, Assert.Single(block.ChildBlocks));
        Assert.Equal(ContainerWidth.Wide, block.Width);
        Assert.Same(icon, block.Icon);
        Assert.True(block.IsCollapsible);
        Assert.True(block.DefaultCollapsed);
        Assert.False(block.HasHeaderDivider);
    }

    [Fact]
    public void WithSubtitleAndWithIcon_Strings_CreateObjects()
    {
        var block = new ContainerBlock([new SectionBlock("Child")], new PlainTextObject("Title"))
            .WithSubtitle("*Subtitle*")
            .WithIcon("https://example.com/icon.png", "Icon");

        Assert.Equal("*Subtitle*", Assert.IsType<MarkdownTextObject>(block.Subtitle).Text);
        Assert.Equal("https://example.com/icon.png", block.Icon!.ImageUrl);
        Assert.Equal("Icon", block.Icon.AltText);
    }

    [Fact]
    public void WithChildBlocks_Enumerable_SkipsNulls()
    {
        var child = new DividerBlock();

        var block = new ContainerBlock([new SectionBlock("Old")], new PlainTextObject("Title"))
            .WithChildBlocks(new List<IContainerChildBlock?> { child, null });

        Assert.Same(child, Assert.Single(block.ChildBlocks));
    }
}