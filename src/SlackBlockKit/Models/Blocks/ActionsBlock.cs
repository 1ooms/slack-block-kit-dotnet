using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents an actions block (<c>type: "actions"</c>) that holds interactive elements such as buttons, select menus, and date pickers.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/actions-block">Slack Actions Block Documentation</seealso>
public record ActionsBlock : Block, IMessageBlock, IModalBlock, IHomeBlock, IContainerChildBlock, ILayoutChildBlock
{
    private const int MaxElements = 25;

    [JsonConstructor]
    public ActionsBlock(IReadOnlyList<IActionsElement> elements, string? blockId = null)
    {
        Elements = elements;
        BlockId = blockId;
    }

    public ActionsBlock(params IActionsElement[] elements)
        : this((IReadOnlyList<IActionsElement>)elements)
    {
    }

    public override string Type => "actions";

    /// <remarks>
    /// The <c>action_id</c> of each element must be unique within the block.
    /// </remarks>
    [JsonPropertyName("elements")]
    public IReadOnlyList<IActionsElement> Elements
    {
        get;
        init => field = ThrowIfDuplicateActionIds(ThrowIfNullOrEmptyOrExceedsCount(Freeze(value), MaxElements));
    }

    public ActionsBlock WithElements(IEnumerable<IActionsElement?> elements)
    {
        return this with { Elements = elements.WhereNotNull() };
    }

    public ActionsBlock WithElements(params IActionsElement?[] elements)
    {
        return WithElements((IEnumerable<IActionsElement?>)elements);
    }

    /// <summary>Returns a copy with <paramref name="elements"/> appended to <see cref="Elements"/>, skipping <c>null</c> items.</summary>
    public ActionsBlock Add(params IActionsElement?[] elements)
    {
        return this with { Elements = [.. Elements, .. elements.WhereNotNull()] };
    }
}