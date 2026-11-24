using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents a plan block (<c>type: "plan"</c>) that organizes and tracks a list of tasks.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/plan-block">Slack Plan Block Documentation</seealso>
public record PlanBlock : Block, IMessageBlock
{
    private const int MaxTasks = 50;

    [JsonConstructor]
    public PlanBlock(string title, IReadOnlyList<TaskCardBlock> tasks, string? blockId = null)
    {
        Title = title;
        Tasks = tasks;
        BlockId = blockId;
    }

    public PlanBlock(string title, params TaskCardBlock[] tasks)
        : this(title, tasks.ToList())
    {
    }

    public override string Type => "plan";

    [JsonPropertyName("title")]
    public string Title
    {
        get;
        init => field = ThrowIfNull(value);
    }

    [JsonPropertyName("tasks")]
    public IReadOnlyList<TaskCardBlock> Tasks
    {
        get;
        init => field = ThrowIfNullOrExceedsCount(Freeze(value), MaxTasks);
    }
}