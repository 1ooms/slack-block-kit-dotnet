using System.Text.Json.Serialization;
using SlackBlockKit.Models.Blocks;
using static SlackBlockKit.Models.Surfaces.SurfaceValidation;

namespace SlackBlockKit.Models.Surfaces;

/// <summary>
/// Represents a message payload with fallback text, blocks and threading, as sent with the
/// <c>chat.postMessage</c> Web API method, incoming webhooks or a <c>response_url</c>.
/// </summary>
/// <remarks>Messages have no <c>"type"</c> property, so none is written.</remarks>
/// <seealso href="https://docs.slack.dev/messaging/#payloads">Slack Message Payload Documentation</seealso>
public record MessageSurface
{
    private const int MaxBlocks = 50;
    private const int MaxDataVisualizationBlocks = 2;
    private const int MaxTableCharacters = 10000;
    private const int MaxDataTableCharacters = 20000;
    private const int MaxMarkdownCharacters = 12000;

    [JsonConstructor]
    public MessageSurface(
        string? text = null,
        IReadOnlyList<IMessageBlock>? blocks = null,
        string? threadTs = null,
        bool? mrkdwn = null)
    {
        Text = text;
        Blocks = blocks;
        ThreadTs = threadTs;
        Mrkdwn = mrkdwn;
    }

    public MessageSurface(params IMessageBlock[] blocks)
        : this(null, blocks.ToList())
    {
    }

    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; init; }

    /// <remarks>
    /// <list type="bullet">
    /// <item>
    /// At most 50 blocks. Only top-level blocks count. Source:
    /// <see href="https://docs.slack.dev/reference/block-kit/blocks">Blocks</see>.
    /// </item>
    /// <item>
    /// At most 2 data visualization blocks. Source:
    /// <see href="https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block">Data visualization block</see>.
    /// </item>
    /// <item>
    /// At most 10,000 characters across the cells of all table blocks, including tables inside containers and layouts. Source:
    /// <see href="https://docs.slack.dev/reference/block-kit/blocks/table-block">Table block</see>.
    /// </item>
    /// <item>
    /// At most 20,000 characters across the cells of all data table blocks. The docs don't say whether tables and
    /// data tables share one budget, so each is counted separately. Source:
    /// <see href="https://docs.slack.dev/reference/block-kit/blocks/data-table-block">Data table block</see>.
    /// </item>
    /// <item>
    /// At most 12,000 characters across all markdown blocks. Source:
    /// <see href="https://docs.slack.dev/reference/block-kit/blocks/markdown-block">Markdown block</see>.
    /// </item>
    /// <item>
    /// Blocks inside a layout, and in its fallback, must also be allowed in messages. Source:
    /// <see href="https://docs.slack.dev/reference/block-kit/blocks/layout-block">Layout block</see>.
    /// </item>
    /// <item>
    /// Top-level <c>block_id</c>s must be unique. Source: the <c>block_id</c> field on every block page, e.g.
    /// <see href="https://docs.slack.dev/reference/block-kit/blocks/section-block">Section block</see>.
    /// </item>
    /// </list>
    /// </remarks>
    [JsonPropertyName("blocks")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<IMessageBlock>? Blocks
    {
        get;
        init
        {
            value = ThrowIfExceedsCount(Freeze(value), MaxBlocks);
            if (value != null)
            {
                var blocks = value.OfType<Block>().ToList();
                ThrowIfDuplicateBlockIds(blocks, nameof(Blocks));
                ThrowIfChildBlocksNotAllowed<IMessageBlock>(blocks, "messages", nameof(Blocks));
                ThrowIfExceedsCountOf<DataVisualizationBlock>(blocks, MaxDataVisualizationBlocks, "data visualization",
                    nameof(Blocks));
                ThrowIfTableCellsExceedLength(blocks, MaxTableCharacters, nameof(Blocks));
                ThrowIfDataTableCellsExceedLength(blocks, MaxDataTableCharacters, nameof(Blocks));
                ThrowIfMarkdownExceedsLength(blocks, MaxMarkdownCharacters, nameof(Blocks));
            }

            field = value;
        }
    }

    [JsonPropertyName("thread_ts")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ThreadTs { get; init; }

    [JsonPropertyName("mrkdwn")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Mrkdwn { get; init; }

    public MessageSurface WithText(string? text) => this with { Text = text };

    public MessageSurface WithBlocks(IEnumerable<IMessageBlock?>? blocks)
    {
        return this with { Blocks = blocks.WhereNotNull() };
    }

    public MessageSurface WithBlocks(params IMessageBlock?[]? blocks)
    {
        return WithBlocks((IEnumerable<IMessageBlock?>?)blocks);
    }

    /// <summary>Returns a copy with <paramref name="blocks"/> appended to <see cref="Blocks"/>, skipping <c>null</c> items.</summary>
    public MessageSurface Add(params IMessageBlock?[] blocks)
    {
        return this with { Blocks = [.. Blocks ?? Array.Empty<IMessageBlock>(), .. blocks.WhereNotNull()] };
    }

    public MessageSurface WithThreadTs(string? threadTs) => this with { ThreadTs = threadTs };

    public MessageSurface WithMrkdwn(bool? mrkdwn = true) => this with { Mrkdwn = mrkdwn };

    /// <summary>Serializes the message to the JSON Slack expects, with <see cref="SlackSerializer"/>.</summary>
    public string ToJson(bool indented = false) => SlackSerializer.Serialize(this, indented);
}