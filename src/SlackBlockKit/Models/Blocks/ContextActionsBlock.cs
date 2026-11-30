using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents a context actions block (<c>type: "context_actions"</c>) that displays interactive action elements in a contextual layout.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/context-actions-block">Slack Context Actions Block Documentation</seealso>
public record ContextActionsBlock : Block, IMessageBlock
{
    private const int MaxElements = 5;

    [JsonConstructor]
    public ContextActionsBlock(IReadOnlyList<IContextActionsElement> elements, string? blockId = null)
    {
        Elements = elements;
        BlockId = blockId;
    }

    public ContextActionsBlock(params IContextActionsElement[] elements)
        : this(elements.ToList())
    {
    }

    public override string Type => "context_actions";

    /// <remarks>
    /// The <c>action_id</c> of each element must be unique within the block.
    /// </remarks>
    [JsonPropertyName("elements")]
    public IReadOnlyList<IContextActionsElement> Elements
    {
        get;
        init => field = ThrowIfDuplicateActionIds(ThrowIfNullOrEmptyOrExceedsCount(Freeze(value), MaxElements));
    }

    public ContextActionsBlock WithElements(IEnumerable<IContextActionsElement?> elements)
    {
        return this with { Elements = elements.WhereNotNull() };
    }

    public ContextActionsBlock WithElements(params IContextActionsElement?[] elements)
    {
        return WithElements((IEnumerable<IContextActionsElement?>)elements);
    }

    public ContextActionsBlock Add(params IContextActionsElement?[] elements)
    {
        return this with { Elements = [.. Elements, .. elements.WhereNotNull()] };
    }
}