namespace SlackBlockKit.Tests;

public class BlocksTests
{
    [Fact]
    public void Actions_CollectsElementsAndSkipsNulls()
    {
        var block = Blocks.Actions(Elements.Button("Go", "go"), null, Elements.DatePicker("date"));

        Assert.Equal(["go", "date"], block.Elements.Cast<ActionElement>().Select(e => e.ActionId));
    }

    [Fact]
    public void Actions_WithoutElements_ThrowsAtTheCallSite()
    {
        Assert.Throws<ArgumentException>(() => Blocks.Actions());
        Assert.Throws<ArgumentException>(() => Blocks.Actions((IActionsElement?)null));
    }

    [Fact]
    public void Actions_AcceptsASpreadList()
    {
        List<IActionsElement> elements = [Elements.Button("Go", "go")];

        Assert.Single(Blocks.Actions([.. elements]).Elements);
    }

    [Fact]
    public void Alert_SetsMarkdownTextAndLevel()
    {
        var alert = Blocks.Alert("*Degraded*", AlertLevel.Error);

        Assert.IsType<MarkdownTextObject>(alert.Text);
        Assert.Equal(AlertLevel.Error, alert.Level);
    }

    [Fact]
    public void Card_SetsContent()
    {
        var card = Blocks.Card(title: CompositionObjects.MarkdownText("*Release*"),
            actions: [Elements.Button("Open", "open")]);

        Assert.Equal("*Release*", card.Title!.Text);
        Assert.Single(card.Actions!);
    }

    [Fact]
    public void Carousel_CollectsCardsAndSkipsNulls()
    {
        var card = Blocks.Card(title: CompositionObjects.MarkdownText("One"));

        Assert.Single(Blocks.Carousel(card, null).Elements);
        Assert.Throws<ArgumentException>(() => Blocks.Carousel());
    }

    [Fact]
    public void Container_SetsTitleAndChildBlocks()
    {
        var container = Blocks.Container("Details", Blocks.Section("Up"), null, Blocks.Divider());

        Assert.Equal("Details", container.Title!.Text);
        Assert.Equal(2, container.ChildBlocks.Count);
        Assert.Throws<ArgumentException>(() => Blocks.Container("Empty"));
    }

    [Fact]
    public void Layout_SetsLabelAndRowsAndSkipsNulls()
    {
        var layout = Blocks.Layout("Summary", Blocks.LayoutRow(Blocks.Section("A")), null);

        Assert.Equal("Summary", layout.Label);
        Assert.Single(layout.Rows);
        Assert.Throws<ArgumentException>(() => Blocks.Layout("Empty"));
    }

    [Fact]
    public void LayoutRow_WrapsBlocksInDefaultItemsAndSkipsNulls()
    {
        var row = Blocks.LayoutRow(Blocks.Section("A"), null, Blocks.Divider());

        Assert.Equal(2, row.Items.Count);
        Assert.IsType<SectionBlock>(row.Items[0].Block);
        Assert.Null(row.Items[0].Width);
        Assert.Null(row.Items[0].HorizontalAlignment);
    }

    [Fact]
    public void LayoutRow_CollectsItemsAndSkipsNulls()
    {
        var item = Blocks.LayoutItem(Blocks.Divider(), LayoutItemWidth.Narrow, LayoutHorizontalAlignment.End);

        var row = Blocks.LayoutRow(item, null);

        Assert.Same(item, Assert.Single(row.Items));
        Assert.Equal(LayoutItemWidth.Narrow, item.Width);
        Assert.Equal(LayoutHorizontalAlignment.End, item.HorizontalAlignment);
    }

    [Fact]
    public void Context_CollectsElementsAndSkipsNulls()
    {
        var context = Blocks.Context(CompositionObjects.MarkdownText("Deployed"), null,
            CompositionObjects.PlainText("by CI"));

        Assert.Equal(2, context.Elements.Count);
        Assert.Throws<ArgumentException>(() => Blocks.Context());
    }

    [Fact]
    public void ContextActions_CollectsElements()
    {
        var block = Blocks.ContextActions(Elements.FeedbackButtons("feedback", "Good", "good", "Bad", "bad"));

        Assert.Single(block.Elements);
        Assert.Throws<ArgumentException>(() => Blocks.ContextActions());
    }

    [Fact]
    public void DataTable_SetsCaptionAndRows()
    {
        var table = Blocks.DataTable("Builds", [new RawTextCell("Name")], null, [new RawTextCell("api")]);

        Assert.Equal("Builds", table.Caption);
        Assert.Equal(2, table.Rows.Count);
        Assert.Throws<ArgumentException>(() => Blocks.DataTable("Empty"));
    }

    [Fact]
    public void DataVisualization_SetsTitleAndChart()
    {
        var chart = new PieChart([new ChartSegment("Done", 3)]);

        var block = Blocks.DataVisualization("Tickets", chart);

        Assert.Equal("Tickets", block.Title);
        Assert.Same(chart, block.Chart);
    }

    [Fact]
    public void SimpleBlocks_SetTheirProperties()
    {
        Assert.Equal("divider_1", Blocks.Divider("divider_1").BlockId);
        Assert.Equal(("F123", "remote"), (Blocks.FileBlock("F123").ExternalId, Blocks.FileBlock("F123").Source));
        Assert.Equal(("Hello", "header_1"), (Blocks.Header("Hello", "header_1").Text.Text,
            Blocks.Header("Hello", "header_1").BlockId));
        Assert.Equal("# Notes", Blocks.Markdown("# Notes").Text);
        Assert.Equal(("t1", TaskCardStatus.Complete),
            (Blocks.TaskCard("t1", "Build", TaskCardStatus.Complete).TaskId,
                Blocks.TaskCard("t1", "Build", TaskCardStatus.Complete).Status));
    }

    [Fact]
    public void Image_SetsUrlAltTextAndTitle()
    {
        var image = Blocks.Image("https://example.com/a.png", "A chart", "Chart");

        Assert.Equal(("https://example.com/a.png", "A chart", "Chart"),
            (image.ImageUrl, image.AltText, image.Title!.Text));
    }

    [Fact]
    public void Input_SetsLabelAndElement()
    {
        var element = Elements.PlainTextInput("comment");

        var input = Blocks.Input("Comment", element);

        Assert.Equal("Comment", input.Label.Text);
        Assert.Same(element, input.Element);
    }

    [Fact]
    public void Plan_CollectsTasksAndSkipsNulls()
    {
        var plan = Blocks.Plan("Deploy", Blocks.TaskCard("t1", "Build", TaskCardStatus.Complete), null);

        Assert.Equal("Deploy", plan.Title);
        Assert.Single(plan.Tasks);
    }

    [Fact]
    public void RichText_CollectsElementsAndSkipsNulls()
    {
        var block = Blocks.RichText(new RichTextSectionElement(new TextElement("Hi")), null);

        Assert.Single(block.Elements);
    }

    [Fact]
    public void Section_String_UsesMarkdown()
    {
        Assert.IsType<MarkdownTextObject>(Blocks.Section("*Status*").Text);
    }

    [Fact]
    public void Section_TextObject_KeepsTheTextObject()
    {
        Assert.IsType<PlainTextObject>(Blocks.Section(CompositionObjects.PlainText("Status")).Text);
    }

    [Fact]
    public void Table_CollectsRowsAndSkipsNulls()
    {
        var table = Blocks.Table([new RawTextCell("a"), new RawTextCell("b")], null);

        Assert.Single(table.Rows);
        Assert.Equal(2, table.Rows[0].Count);
    }

    [Fact]
    public void Video_SetsRequiredProperties()
    {
        var video = Blocks.Video("Demo", "Product demo", "https://example.com/t.png", "https://example.com/v");

        Assert.Equal(("Demo", "Product demo"), (video.AltText, video.Title.Text));
    }

    [Fact]
    public void TextCell_SetsText()
    {
        Assert.Equal("api", Blocks.RawTextCell("api").Text);
    }

    [Fact]
    public void NumberCell_SetsValueAndText()
    {
        var cell = Blocks.RawNumberCell(99.9, "99.9%");

        Assert.Equal((99.9, "99.9%"), (cell.Value, cell.Text));
    }

    [Fact]
    public void ActionCell_SetsButtonAndFallback()
    {
        var button = Elements.Button("Retry", "retry");
        var fallback = Blocks.RawTextCell("Retry");

        var cell = Blocks.ActionCell(button, fallback);

        Assert.Same(button, cell.Element);
        Assert.Same(fallback, cell.Fallback);
        Assert.Null(Blocks.ActionCell(button).Fallback);
    }

    [Fact]
    public void CellFactories_FillTablesWithoutConstructors()
    {
        var table = Blocks.Table([Blocks.RawTextCell("Service"), Blocks.RawTextCell("Uptime")],
            [Blocks.RawTextCell("api"), Blocks.RawNumberCell(99.9, "99.9%")]);
        var dataTable = Blocks.DataTable("Builds",
            [Blocks.RawTextCell("Service"), Blocks.RawTextCell("Action")],
            [Blocks.RawTextCell("api"), Blocks.ActionCell(Elements.Button("Retry", "retry"))]);

        Assert.Equal(2, table.Rows.Count);
        Assert.IsType<ActionCell>(dataTable.Rows[1][1]);
    }

    [Fact]
    public void EveryBlock_HasAFactoryMethod()
    {
        AssertEveryModelHasAFactoryMethod(typeof(Blocks),
            type => type.IsSubclassOf(typeof(Block)) || typeof(ITableCell).IsAssignableFrom(type) ||
                    typeof(IDataTableCell).IsAssignableFrom(type));
    }

    [Fact]
    public void Pie_CollectsSegmentsAndSkipsNulls()
    {
        var pie = Blocks.PieChart(Blocks.ChartSegment("Done", 12), null, Blocks.ChartSegment("Open", 5));

        AssertSameJson(new PieChart([new ChartSegment("Done", 12), new ChartSegment("Open", 5)]), pie);
    }

    [Fact]
    public void Pie_WithoutSegments_Throws()
    {
        Assert.Throws<ArgumentException>(() => Blocks.PieChart());
        Assert.Throws<ArgumentException>(() => Blocks.PieChart((ChartSegment?)null));
    }

    [Fact]
    public void Bar_SetsAxisConfigAndCollectsSeries()
    {
        var bar = Blocks.BarChart(Blocks.ChartAxisConfig("Mon", "Tue"),
            Blocks.ChartDataSeries("Builds", Blocks.ChartDataPoint("Mon", 3), null, Blocks.ChartDataPoint("Tue", 5)),
            null);

        AssertSameJson(new BarChart(
            [new ChartDataSeries("Builds", [new ChartDataPoint("Mon", 3), new ChartDataPoint("Tue", 5)])],
            new ChartAxisConfig(["Mon", "Tue"])), bar);
    }

    [Fact]
    public void Line_CreatesALineChart()
    {
        var line = Blocks.LineChart(Blocks.ChartAxisConfig("Mon"),
            Blocks.ChartDataSeries("Latency", Blocks.ChartDataPoint("Mon", 120)));

        AssertSameJson(new LineChart([new ChartDataSeries("Latency", [new ChartDataPoint("Mon", 120)])],
            new ChartAxisConfig(["Mon"])), line);
    }

    [Fact]
    public void Area_CreatesAnAreaChart()
    {
        var area = Blocks.AreaChart(Blocks.ChartAxisConfig("Mon"),
            Blocks.ChartDataSeries("Traffic", Blocks.ChartDataPoint("Mon", 800)));

        AssertSameJson(new AreaChart([new ChartDataSeries("Traffic", [new ChartDataPoint("Mon", 800)])],
            new ChartAxisConfig(["Mon"])), area);
    }

    [Fact]
    public void SeriesCharts_ValidateSeriesAgainstCategories()
    {
        Assert.Throws<ArgumentException>(() => Blocks.BarChart(Blocks.ChartAxisConfig("Mon", "Tue"),
            Blocks.ChartDataSeries("Builds", Blocks.ChartDataPoint("Mon", 3))));
        Assert.Throws<ArgumentException>(() => Blocks.BarChart(Blocks.ChartAxisConfig("Mon")));
    }

    [Fact]
    public void AxisConfig_CollectsCategoriesAndSkipsNulls()
    {
        var axisConfig = Blocks.ChartAxisConfig("Mon", null, "Tue").WithXLabel("Day");

        Assert.Equal(["Mon", "Tue"], axisConfig.Categories);
        Assert.Equal("Day", axisConfig.XLabel);
        Assert.Throws<ArgumentException>(() => Blocks.ChartAxisConfig());
    }

    [Fact]
    public void Series_SetsNameAndCollectsPoints()
    {
        var series = Blocks.ChartDataSeries("Builds", Blocks.ChartDataPoint("Mon", 3), null);

        Assert.Equal("Builds", series.Name);
        Assert.Equal(("Mon", 3d), (series.Data[0].Label, series.Data[0].Value));
        Assert.Throws<ArgumentException>(() => Blocks.ChartDataSeries("Empty"));
    }

    [Fact]
    public void Charts_CanBeImportedWithTheOtherFactories()
    {
        var block = Blocks.DataVisualization("Tickets", Blocks.PieChart(Blocks.ChartSegment("Done", 12)));

        Assert.IsType<PieChart>(block.Chart);
    }

    private static void AssertSameJson(object expected, object actual)
    {
        Assert.Equal(SlackSerializer.Serialize(expected), SlackSerializer.Serialize(actual));
    }
}