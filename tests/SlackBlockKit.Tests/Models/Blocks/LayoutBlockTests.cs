namespace SlackBlockKit.Tests.Models.Blocks;

public class LayoutBlockTests
{
    /// <summary>
    /// Which blocks a layout item accepts, following the allowed child blocks on Slack's layout block page.
    /// </summary>
    public static TheoryData<Type, bool> ChildAvailability => new()
    {
        { typeof(ActionsBlock), true },
        { typeof(AlertBlock), true },
        { typeof(CardBlock), true },
        { typeof(CarouselBlock), true },
        { typeof(ContainerBlock), true },
        { typeof(ContextActionsBlock), false },
        { typeof(ContextBlock), true },
        { typeof(DataTableBlock), true },
        { typeof(DataVisualizationBlock), true },
        { typeof(DividerBlock), true },
        { typeof(FileBlock), true },
        { typeof(HeaderBlock), true },
        { typeof(ImageBlock), true },
        { typeof(InputBlock), true },
        { typeof(LayoutBlock), false },
        { typeof(MarkdownBlock), false },
        { typeof(PlanBlock), false },
        { typeof(RichTextBlock), true },
        { typeof(SectionBlock), true },
        { typeof(TableBlock), true },
        { typeof(TaskCardBlock), false },
        { typeof(VideoBlock), true }
    };

    /// <summary>
    /// Which blocks a layout's fallback accepts, following the fallback behavior on Slack's layout block page.
    /// </summary>
    public static TheoryData<Type, bool> FallbackAvailability => new()
    {
        { typeof(ActionsBlock), false },
        { typeof(AlertBlock), false },
        { typeof(CardBlock), false },
        { typeof(CarouselBlock), false },
        { typeof(ContainerBlock), false },
        { typeof(ContextActionsBlock), false },
        { typeof(ContextBlock), true },
        { typeof(DataTableBlock), false },
        { typeof(DataVisualizationBlock), false },
        { typeof(DividerBlock), true },
        { typeof(FileBlock), false },
        { typeof(HeaderBlock), true },
        { typeof(ImageBlock), true },
        { typeof(InputBlock), false },
        { typeof(LayoutBlock), false },
        { typeof(MarkdownBlock), false },
        { typeof(PlanBlock), false },
        { typeof(RichTextBlock), true },
        { typeof(SectionBlock), true },
        { typeof(TableBlock), true },
        { typeof(TaskCardBlock), false },
        { typeof(VideoBlock), true }
    };

    private static List<LayoutRow> Rows() => [new LayoutRow(new LayoutItem(new SectionBlock("Child")))];

    private static LayoutRow Row(params ILayoutChildBlock[] blocks) =>
        new(blocks.Select(block => new LayoutItem(block)).ToList());

    [Fact]
    public void Constructor_SetsAllProperties()
    {
        var rows = Rows();
        List<ILayoutFallbackBlock> fallback = [new SectionBlock("Fallback")];

        var block = new LayoutBlock("Label", rows, true, LayoutGridLines.Rows, fallback, "layout_1");

        Assert.Equal("Label", block.Label);
        Assert.Equal(rows, block.Rows);
        Assert.True(block.IsLabelVisible);
        Assert.Equal(LayoutGridLines.Rows, block.GridLines);
        Assert.Equal(fallback, block.Fallback);
        Assert.Equal("layout_1", block.BlockId);
        Assert.Equal("layout", block.Type);
    }

    [Fact]
    public void Serialize_WritesAllFields()
    {
        var row = new LayoutRow(
            new LayoutItem(new SectionBlock("Stage")),
            new LayoutItem(new DividerBlock(), LayoutItemWidth.Narrow, LayoutHorizontalAlignment.End));

        var json = ToJson(new LayoutBlock("Deal summary", [row], true, LayoutGridLines.Outer,
            [new SectionBlock("Fallback")], "layout_1"));

        AssertProperties(json, "type", "label", "rows", "is_label_visible", "grid_lines", "fallback", "block_id");
        Assert.Equal("layout", json.GetProperty("type").GetString());
        Assert.Equal("Deal summary", json.GetProperty("label").GetString());
        Assert.True(json.GetProperty("is_label_visible").GetBoolean());
        Assert.Equal("outer", json.GetProperty("grid_lines").GetString());
        Assert.Equal("section", json.GetProperty("fallback")[0].GetProperty("type").GetString());

        var items = json.GetProperty("rows")[0].GetProperty("items");
        Assert.Equal(["section", "divider"],
            items.EnumerateArray().Select(item => item.GetProperty("block").GetProperty("type").GetString()));
        Assert.Equal("narrow", items[1].GetProperty("width").GetString());
        Assert.Equal("end", items[1].GetProperty("horizontal_alignment").GetString());
    }

    [Fact]
    public void Serialize_OmitsNullFields()
    {
        AssertProperties(ToJson(new LayoutBlock("Label", Rows())), "type", "label", "rows");
    }

    [Fact]
    public void Serialize_WritesEmptyFallback()
    {
        var json = ToJson(new LayoutBlock("Label", Rows(), fallback: []));

        Assert.Equal(0, json.GetProperty("fallback").GetArrayLength());
    }

    [Theory]
    [InlineData(LayoutGridLines.None, "none")]
    [InlineData(LayoutGridLines.Rows, "rows")]
    [InlineData(LayoutGridLines.Outer, "outer")]
    public void GridLines_SerializesAsSnakeCase(LayoutGridLines gridLines, string expected)
    {
        var json = ToJson(new LayoutBlock("Label", Rows(), gridLines: gridLines));

        Assert.Equal(expected, json.GetProperty("grid_lines").GetString());
    }

    [Fact]
    public void Label_ThrowsWhenNullEmptyOrLongerThan150Characters()
    {
        Assert.NotNull(new LayoutBlock(Chars(150), Rows()));
        Assert.Throws<ArgumentNullException>(() => new LayoutBlock(null!, Rows()));
        Assert.Throws<ArgumentException>(() => new LayoutBlock("", Rows()));
        Assert.Throws<ArgumentException>(() => new LayoutBlock(Chars(151), Rows()));
    }

    [Fact]
    public void Rows_ThrowsWhenNullOrEmpty()
    {
        Assert.Throws<ArgumentNullException>(() => new LayoutBlock("Label", null!));
        Assert.Throws<ArgumentException>(() => new LayoutBlock("Label", []));
    }

    [Fact]
    public void Rows_AllowsUpTo5RowsOf3Items()
    {
        var rows = Enumerable.Range(0, 5)
            .Select(_ => Row(new DividerBlock(), new DividerBlock(), new DividerBlock()))
            .ToList();

        Assert.Equal(15, new LayoutBlock("Label", rows).Rows.Sum(row => row.Items.Count));

        rows.Add(Row(new DividerBlock()));
        var exception = Assert.Throws<ArgumentException>(() => new LayoutBlock("Label", rows));
        Assert.Equal("Rows", exception.ParamName);
    }

    [Fact]
    public void Rows_AllowsContainerInsideLayout()
    {
        var container = new ContainerBlock([RichTextBlockOf()], new PlainTextObject("Container"));

        Assert.NotNull(new LayoutBlock("Label", [Row(container)]));
    }

    [Fact]
    public void Rows_ThrowsWhenContainerHoldsAnotherLayout()
    {
        var inner = new LayoutBlock("Inner", [Row(RichTextBlockOf())]);
        var container = new ContainerBlock([inner], new PlainTextObject("Container"));

        var exception = Assert.Throws<ArgumentException>(() => new LayoutBlock("Outer", [Row(container)]));
        Assert.Equal("Rows", exception.ParamName);
    }

    [Theory]
    [MemberData(nameof(ChildAvailability))]
    public void Block_ImplementsLayoutChildInterfaceOnlyWhenSupported(Type block, bool allowed)
    {
        Assert.Equal(allowed, typeof(ILayoutChildBlock).IsAssignableFrom(block));
    }

    [Theory]
    [MemberData(nameof(FallbackAvailability))]
    public void Block_ImplementsLayoutFallbackInterfaceOnlyWhenSupported(Type block, bool allowed)
    {
        Assert.Equal(allowed, typeof(ILayoutFallbackBlock).IsAssignableFrom(block));
    }

    [Fact]
    public void Availability_CoversEveryBlock()
    {
        var blocks = typeof(Block).Assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } && type.IsSubclassOf(typeof(Block)))
            .ToList();

        var children = ChildAvailability.Select(row => (Type)row[0]).ToHashSet();
        var fallback = FallbackAvailability.Select(row => (Type)row[0]).ToHashSet();
        Assert.All(blocks, block => Assert.Contains(block, children));
        Assert.All(blocks, block => Assert.Contains(block, fallback));
    }

    [Fact]
    public void Deserialize_ReadsSlackPayload()
    {
        const string json = """
            {
              "type": "layout",
              "block_id": "deal_summary_layout",
              "label": "Deal summary",
              "is_label_visible": true,
              "grid_lines": "rows",
              "rows": [
                {
                  "items": [
                    { "block": { "type": "section", "text": { "type": "mrkdwn", "text": "*Stage*" } } },
                    { "block": { "type": "section", "text": { "type": "mrkdwn", "text": "*Amount*" } }, "width": "wide" }
                  ]
                },
                {
                  "items": [
                    {
                      "width": "narrow",
                      "horizontal_alignment": "end",
                      "block": {
                        "type": "actions",
                        "elements": [
                          { "type": "button", "text": { "type": "plain_text", "text": "Approve" }, "action_id": "approve", "style": "primary" }
                        ]
                      }
                    }
                  ]
                }
              ],
              "fallback": []
            }
            """;

        var block = SlackSerializer.Deserialize<LayoutBlock>(json)!;

        Assert.Equal("deal_summary_layout", block.BlockId);
        Assert.Equal("Deal summary", block.Label);
        Assert.True(block.IsLabelVisible);
        Assert.Equal(LayoutGridLines.Rows, block.GridLines);
        Assert.Empty(block.Fallback!);
        Assert.Equal(2, block.Rows.Count);
        Assert.IsType<SectionBlock>(block.Rows[0].Items[0].Block);
        Assert.Equal(LayoutItemWidth.Wide, block.Rows[0].Items[1].Width);

        var item = Assert.Single(block.Rows[1].Items);
        Assert.IsType<ActionsBlock>(item.Block);
        Assert.Equal(LayoutItemWidth.Narrow, item.Width);
        Assert.Equal(LayoutHorizontalAlignment.End, item.HorizontalAlignment);
    }

    [Fact]
    public void Deserialize_ThrowsOnUnsupportedChildBlock()
    {
        var markdown = SlackSerializer.Serialize(new MarkdownBlock("*Hi*"));
        var json = $$"""{"type":"layout","label":"L","rows":[{"items":[{"block":{{markdown}}}]}]}""";

        var exception = Assert.Throws<JsonException>(() => SlackSerializer.Deserialize<LayoutBlock>(json));
        Assert.Contains("ILayoutChildBlock", exception.Message);
    }

    [Fact]
    public void Deserialize_ThrowsOnUnsupportedFallbackBlock()
    {
        var actions = SlackSerializer.Serialize(new ActionsBlock([new ButtonElement("Go", "go")]));
        var json = $$$"""{"type":"layout","label":"L","rows":[{"items":[{"block":{"type":"divider"}}]}],"fallback":[{{{actions}}}]}""";

        var exception = Assert.Throws<JsonException>(() => SlackSerializer.Deserialize<LayoutBlock>(json));
        Assert.Contains("ILayoutFallbackBlock", exception.Message);
    }

    [Fact]
    public void RoundTrip_PreservesValues()
    {
        var block = new LayoutBlock("Label", [Row(new SectionBlock("A"), new DividerBlock())], false,
            LayoutGridLines.None, [new HeaderBlock("Fallback")], "layout_1");

        var copy = RoundTrip(block);

        Assert.Equal(SlackSerializer.Serialize(block), SlackSerializer.Serialize(copy));
        Assert.IsType<HeaderBlock>(Assert.Single(copy.Fallback!));
    }

    [Fact]
    public void WithMethods_SetEveryProperty()
    {
        var row = Row(new DividerBlock());
        var fallback = new SectionBlock("Fallback");

        var block = new LayoutBlock("Old", Rows())
            .WithLabel("Label")
            .WithRows(row, null)
            .WithIsLabelVisible()
            .WithGridLines(LayoutGridLines.Outer)
            .WithFallback(fallback, null);

        Assert.Equal("Label", block.Label);
        Assert.Same(row, Assert.Single(block.Rows));
        Assert.True(block.IsLabelVisible);
        Assert.Equal(LayoutGridLines.Outer, block.GridLines);
        Assert.Same(fallback, Assert.Single(block.Fallback!));
    }

    [Fact]
    public void WithEnumerableMethods_SkipNulls()
    {
        var row = Row(new DividerBlock());
        var fallback = new DividerBlock();

        var block = new LayoutBlock("Label", Rows())
            .WithRows(new List<LayoutRow?> { row, null })
            .WithFallback(new List<ILayoutFallbackBlock?> { fallback, null });

        Assert.Same(row, Assert.Single(block.Rows));
        Assert.Same(fallback, Assert.Single(block.Fallback!));
        Assert.Null(block.WithFallback((IEnumerable<ILayoutFallbackBlock?>?)null).Fallback);
    }

    [Fact]
    public void Add_AppendsRowsAndSkipsNulls()
    {
        var block = new LayoutBlock("Label", Rows()).Add(Row(new DividerBlock()), null);

        Assert.Equal(2, block.Rows.Count);
    }

    [Fact]
    public void Add_ThrowsWhenItExceeds5Rows()
    {
        var block = new LayoutBlock("Label", Enumerable.Range(0, 5).Select(_ => Row(new DividerBlock())).ToList());

        Assert.Throws<ArgumentException>(() => block.Add(Row(new DividerBlock())));
    }
}
