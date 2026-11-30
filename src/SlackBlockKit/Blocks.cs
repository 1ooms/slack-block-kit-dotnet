using SlackBlockKit.Models.Blocks;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.Elements;

namespace SlackBlockKit;

/// <summary>
/// Creates every Slack Block Kit layout block, e.g. <c>Blocks.Header("Hello")</c> or
/// <c>Blocks.Actions(Elements.Button("Go", "go"))</c>.
/// </summary>
/// <remarks>
/// The methods that take <c>params</c> skip <c>null</c> items, so a block can be added conditionally, e.g.
/// <c>Context(Text.Markdown("Deployed"), isRollback ? Text.Markdown("Rolled back") : null)</c>. Blocks that Slack doesn't
/// allow empty, such as actions blocks, throw an <see cref="ArgumentException"/> when they contain no items.
/// </remarks>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks">Slack Blocks Documentation</seealso>
public static class Blocks
{
    public static ActionsBlock Actions(params IActionsElement?[] elements)
    {
        return new ActionsBlock(elements.WhereNotNull());
    }

    public static AlertBlock Alert(string text, AlertLevel level = AlertLevel.Default)
    {
        return new AlertBlock(text, level);
    }

    public static CardBlock Card(TextObject? title = null, TextObject? subtitle = null, TextObject? body = null,
        TextObject? subtext = null, ImageElement? heroImage = null, ImageElement? icon = null,
        SlackIconObject? slackIcon = null, IReadOnlyList<ButtonElement>? actions = null)
    {
        return new CardBlock(title, subtitle, body, subtext, heroImage, icon, slackIcon, actions);
    }

    public static CarouselBlock Carousel(params CardBlock?[] cards)
    {
        return new CarouselBlock(cards.WhereNotNull());
    }

    public static ContainerBlock Container(string title, params IContainerChildBlock?[] childBlocks)
    {
        return new ContainerBlock(childBlocks.WhereNotNull(), new PlainTextObject(title));
    }

    public static ContextActionsBlock ContextActions(params IContextActionsElement?[] elements)
    {
        return new ContextActionsBlock(elements.WhereNotNull());
    }

    public static ContextBlock Context(params IContextElement?[] elements)
    {
        return new ContextBlock(elements.WhereNotNull());
    }

    public static DataTableBlock DataTable(string caption, params IReadOnlyList<IDataTableCell>?[] rows)
    {
        return new DataTableBlock(caption, rows.WhereNotNull());
    }

    public static DataVisualizationBlock DataVisualization(string title, Chart chart)
    {
        return new DataVisualizationBlock(title, chart);
    }

    public static DividerBlock Divider(string? blockId = null)
    {
        return new DividerBlock(blockId);
    }

    public static FileBlock FileBlock(string externalId, string source = "remote")
    {
        return new FileBlock(externalId, source);
    }

    public static HeaderBlock Header(string text, string? blockId = null)
    {
        return new HeaderBlock(text, blockId);
    }

    public static ImageBlock Image(string imageUrl, string altText, string? title = null)
    {
        return ImageBlock.FromImageUrl(altText, imageUrl, title);
    }

    public static InputBlock Input(string label, IInputElement element)
    {
        return new InputBlock(label, element);
    }

    public static LayoutBlock Layout(string label, params LayoutRow?[] rows)
    {
        return new LayoutBlock(label, rows.WhereNotNull());
    }

    public static MarkdownBlock Markdown(string text)
    {
        return new MarkdownBlock(text);
    }

    public static PlanBlock Plan(string title, params TaskCardBlock?[] tasks)
    {
        return new PlanBlock(title, tasks.WhereNotNull());
    }

    public static RichTextBlock RichText(params RichTextElement?[] elements)
    {
        return new RichTextBlock(elements.WhereNotNull());
    }

    public static SectionBlock Section(string markdownText)
    {
        return new SectionBlock(markdownText);
    }

    public static SectionBlock Section(TextObject text)
    {
        return new SectionBlock(text);
    }

    public static TableBlock Table(params IReadOnlyList<ITableCell>?[] rows)
    {
        return new TableBlock(rows.WhereNotNull());
    }

    public static TaskCardBlock TaskCard(string taskId, string title, TaskCardStatus status)
    {
        return new TaskCardBlock(taskId, title, status);
    }

    public static VideoBlock Video(string altText, string title, string thumbnailUrl, string videoUrl)
    {
        return new VideoBlock(altText, title, thumbnailUrl, videoUrl);
    }

    // Layout rows and items

    public static LayoutRow LayoutRow(params LayoutItem?[] items)
    {
        return new LayoutRow(items.WhereNotNull());
    }

    public static LayoutRow LayoutRow(params ILayoutChildBlock?[] blocks)
    {
        return new LayoutRow(blocks.WhereNotNull().Select(block => new LayoutItem(block)).ToList());
    }

    public static LayoutItem LayoutItem(ILayoutChildBlock block, LayoutItemWidth? width = null,
        LayoutHorizontalAlignment? horizontalAlignment = null)
    {
        return new LayoutItem(block, width, horizontalAlignment);
    }

    // Cells

    public static ActionCell ActionCell(ButtonElement button, IActionCellFallbackObject? fallback = null)
    {
        return new ActionCell(button, fallback);
    }

    public static RawNumberCell RawNumberCell(double value, string text)
    {
        return new RawNumberCell(value, text);
    }

    public static RawTextCell RawTextCell(string text)
    {
        return new RawTextCell(text);
    }

    // Charts

    public static AreaChart AreaChart(ChartAxisConfig axisConfig, params ChartDataSeries?[] series)
    {
        return new AreaChart(series.WhereNotNull(), axisConfig);
    }

    public static BarChart BarChart(ChartAxisConfig axisConfig, params ChartDataSeries?[] series)
    {
        return new BarChart(series.WhereNotNull(), axisConfig);
    }

    public static LineChart LineChart(ChartAxisConfig axisConfig, params ChartDataSeries?[] series)
    {
        return new LineChart(series.WhereNotNull(), axisConfig);
    }

    public static PieChart PieChart(params ChartSegment?[] segments)
    {
        return new PieChart(segments.WhereNotNull());
    }

    // Chart data

    public static ChartAxisConfig ChartAxisConfig(params string?[] categories)
    {
        return new ChartAxisConfig(categories.WhereNotNull());
    }

    public static ChartDataPoint ChartDataPoint(string label, double value)
    {
        return new ChartDataPoint(label, value);
    }

    public static ChartDataSeries ChartDataSeries(string name, params ChartDataPoint?[] data)
    {
        return new ChartDataSeries(name, data.WhereNotNull());
    }

    public static ChartSegment ChartSegment(string label, double value)
    {
        return new ChartSegment(label, value);
    }
}