using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.Elements;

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

    [JsonPropertyName("title")]
    public string Title
    {
        get;
        init => field = ThrowIfNull(value);
    }

    [JsonPropertyName("status")] public TaskCardStatus Status { get; init; }

    [JsonPropertyName("details")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextBlock? Details { get; init; }

    [JsonPropertyName("output")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextBlock? Output { get; init; }

    [JsonPropertyName("sources")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<UrlSourceElement>? Sources
    {
        get;
        init => field = Freeze(value);
    }

    [JsonPropertyName("icon")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonConverter(typeof(SlackIconConverter))]
    public SlackIcon? Icon { get; init; }

    [JsonPropertyName("hide_title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? HideTitle { get; init; }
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