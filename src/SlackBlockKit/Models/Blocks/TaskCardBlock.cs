using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.Elements;
using SlackBlockKit.Models.Elements.RichText;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents a task card block (<c>type: "task_card"</c>) that displays a card for an individual task with status, details, and output.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/task-card-block">Slack Task Card Block Documentation</seealso>
public record TaskCardBlock : Block, IMessageBlock
{
    public TaskCardBlock(
        string taskId,
        string title,
        TaskCardStatus status,
        RichTextBlock? details = null,
        RichTextBlock? output = null,
        IReadOnlyList<UrlSourceElement>? sources = null,
        SlackIcon? icon = null,
        bool? hideTitle = null,
        string? blockId = null)
    {
        TaskId = taskId;
        Title = title;
        Status = status;
        Details = details;
        Output = output;
        Sources = sources;
        Icon = icon;
        HideTitle = hideTitle;
        BlockId = blockId;
    }

    public override string Type => "task_card";

    [JsonPropertyName("task_id")]
    public string TaskId
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public TaskCardBlock WithTaskId(string taskId) => this with { TaskId = taskId };

    [JsonPropertyName("title")]
    public string Title
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public TaskCardBlock WithTitle(string title) => this with { Title = title };

    [JsonPropertyName("status")] public TaskCardStatus Status { get; init; }

    public TaskCardBlock WithStatus(TaskCardStatus status) => this with { Status = status };

    [JsonPropertyName("details")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextBlock? Details { get; init; }

    public TaskCardBlock WithDetails(RichTextBlock? details) => this with { Details = details };

    public TaskCardBlock WithDetails(string text) => WithDetails(TextBlock(text));

    [JsonPropertyName("output")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextBlock? Output { get; init; }

    public TaskCardBlock WithOutput(RichTextBlock? output) => this with { Output = output };

    public TaskCardBlock WithOutput(string text) => WithOutput(TextBlock(text));

    [JsonPropertyName("sources")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<UrlSourceElement>? Sources
    {
        get;
        init => field = Freeze(value);
    }

    public TaskCardBlock WithSources(IEnumerable<UrlSourceElement?>? sources)
    {
        return this with { Sources = sources.WhereNotNull() };
    }

    public TaskCardBlock WithSources(params UrlSourceElement?[]? sources)
    {
        return WithSources((IEnumerable<UrlSourceElement?>?)sources);
    }

    [JsonPropertyName("icon")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonConverter(typeof(SlackIconConverter))]
    public SlackIcon? Icon { get; init; }

    public TaskCardBlock WithIcon(SlackIcon? icon) => this with { Icon = icon };

    [JsonPropertyName("hide_title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? HideTitle { get; init; }

    public TaskCardBlock WithHideTitle(bool? hideTitle = true) => this with { HideTitle = hideTitle };

    private static RichTextBlock TextBlock(string text)
    {
        return new RichTextBlock([new RichTextSectionElement(new TextElement(text))]);
    }
}

/// <summary>
/// Predefined status values for a task card block.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/task-card-block">Slack Task Card Block Documentation</seealso>
public enum TaskCardStatus
{
    InProgress,
    Complete,
    Error
}