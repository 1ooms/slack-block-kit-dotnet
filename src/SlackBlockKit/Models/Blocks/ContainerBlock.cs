using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.Elements;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents a container block (<c>type: "container"</c>) that groups other blocks with optional collapsible controls and header styling.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/container-block">Slack Container Block Documentation</seealso>
public record ContainerBlock : Block, IMessageBlock, IHomeBlock, ILayoutChildBlock
{
    private const int MaxTitleLength = 150;
    private const int MaxSubtitleLength = 150;
    private const int MaxChildBlocks = 10;

    public ContainerBlock(
        IReadOnlyList<IContainerChildBlock> childBlocks,
        PlainTextObject? title = null,
        RichTextBlock? richTextTitle = null,
        TextObject? subtitle = null,
        string? blockId = null,
        ContainerWidth? width = null,
        ImageElement? icon = null,
        bool? isCollapsible = null,
        bool? defaultCollapsed = null,
        bool? hasHeaderDivider = null)
    {
        ValidateTitle(title, richTextTitle);

        if (title != null) Title = title;
        if (richTextTitle != null) RichTextTitle = richTextTitle;
        Subtitle = subtitle;
        ChildBlocks = childBlocks;
        BlockId = blockId;
        Width = width;
        Icon = icon;
        IsCollapsible = isCollapsible;
        DefaultCollapsed = defaultCollapsed;
        HasHeaderDivider = hasHeaderDivider;
    }

    public override string Type => "container";

    /// <remarks>
    /// At least one of <see cref="Title"/> or <see cref="RichTextTitle"/> must be set.
    /// Both may be set, in which case Slack displays <see cref="RichTextTitle"/> and ignores <see cref="Title"/>.
    /// </remarks>
    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PlainTextObject? Title
    {
        get;
        init
        {
            ThrowIfExceedsLength(value, MaxTitleLength);
            ValidateTitle(value, RichTextTitle);
            field = value;
        }
    }

    /// <remarks>
    /// At least one of <see cref="Title"/> or <see cref="RichTextTitle"/> must be set.
    /// If both are set, <see cref="RichTextTitle"/> takes precedence over <see cref="Title"/>.
    /// </remarks>
    [JsonPropertyName("rich_text_title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextBlock? RichTextTitle
    {
        get;
        init
        {
            ValidateTitle(Title, value);
            field = value;
        }
    }

    [JsonPropertyName("subtitle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TextObject? Subtitle
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxSubtitleLength);
    }

    /// <remarks>
    /// A layout here can't hold another container, because Slack allows layouts and containers to nest at most two
    /// levels deep.
    /// </remarks>
    [JsonPropertyName("child_blocks")]
    public IReadOnlyList<IContainerChildBlock> ChildBlocks
    {
        get;
        init
        {
            value = ThrowIfNullOrEmptyOrExceedsCount(Freeze(value), MaxChildBlocks);
            if (value.OfType<LayoutBlock>().SelectMany(layout => layout.Rows).SelectMany(row => row.Items)
                .Any(item => item.Block is ContainerBlock))
                throw new ArgumentException(
                    $"{nameof(ChildBlocks)} cannot contain a layout block that holds a container, because layouts and containers can only be nested two levels deep.",
                    nameof(ChildBlocks));

            field = value;
        }
    }

    [JsonPropertyName("width")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ContainerWidth? Width { get; init; }

    [JsonPropertyName("icon")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImageElement? Icon { get; init; }

    [JsonPropertyName("is_collapsible")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsCollapsible { get; init; }

    [JsonPropertyName("default_collapsed")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? DefaultCollapsed { get; init; }

    [JsonPropertyName("has_header_divider")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? HasHeaderDivider { get; init; }

    public ContainerBlock WithTitle(PlainTextObject? title) => this with { Title = title };

    public ContainerBlock WithRichTextTitle(RichTextBlock? richTextTitle)
    {
        return this with { RichTextTitle = richTextTitle };
    }

    public ContainerBlock WithSubtitle(TextObject? subtitle) => this with { Subtitle = subtitle };

    public ContainerBlock WithSubtitle(string markdownText) => WithSubtitle(new MarkdownTextObject(markdownText));

    public ContainerBlock WithChildBlocks(IEnumerable<IContainerChildBlock?> childBlocks)
    {
        return this with { ChildBlocks = childBlocks.WhereNotNull() };
    }

    public ContainerBlock WithChildBlocks(params IContainerChildBlock?[] childBlocks)
    {
        return WithChildBlocks((IEnumerable<IContainerChildBlock?>)childBlocks);
    }

    public ContainerBlock WithWidth(ContainerWidth? width) => this with { Width = width };

    public ContainerBlock WithIcon(ImageElement? icon) => this with { Icon = icon };

    public ContainerBlock WithIcon(string imageUrl, string altText)
    {
        return WithIcon(ImageElement.FromImageUrl(altText, imageUrl));
    }

    public ContainerBlock WithIsCollapsible(bool? isCollapsible = true) => this with { IsCollapsible = isCollapsible };

    public ContainerBlock WithDefaultCollapsed(bool? defaultCollapsed = true)
    {
        return this with { DefaultCollapsed = defaultCollapsed };
    }

    public ContainerBlock WithHasHeaderDivider(bool? hasHeaderDivider = true)
    {
        return this with { HasHeaderDivider = hasHeaderDivider };
    }

    private static void ValidateTitle(PlainTextObject? title, RichTextBlock? richTextTitle)
    {
        if (title == null && richTextTitle == null)
            throw new ArgumentException("Either title or rich_text_title is required for a ContainerBlock.");
    }

    public ContainerBlock Add(params IContainerChildBlock?[] blocks)
    {
        return this with { ChildBlocks = [.. ChildBlocks, .. blocks.WhereNotNull()] };
    }
}

/// <summary>
/// Marks a block as allowed inside a container block (<see cref="ContainerBlock.ChildBlocks"/>).
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/container-block">Slack Container Block Documentation</seealso>
[JsonConverter(typeof(InterfaceBlockConverter<IContainerChildBlock>))]
public interface IContainerChildBlock;

/// <summary>
/// Specifies the width layout options for a container block.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/container-block">Slack Container Block Documentation</seealso>
public enum ContainerWidth
{
    Narrow,
    Standard,
    Wide,
    Full
}