using System.Text.Json.Serialization;
using SlackBlockKit.Models.Blocks;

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

    [JsonPropertyName("blocks")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<IMessageBlock>? Blocks
    {
        get;
        init => field = ThrowIfExceedsCount(Freeze(value), MaxBlocks);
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