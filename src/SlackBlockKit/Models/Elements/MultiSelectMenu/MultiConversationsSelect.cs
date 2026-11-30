using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a multi-select menu element that allows selecting multiple conversations (channels, DMs, MPIMs).
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/multi-select-menu-element#conversation_multi_select">Slack Multi-Select Menu Conversations Documentation</seealso>
public record MultiConversationsSelect : MultiSelectMenuBase, IFocusableElement
{
    public MultiConversationsSelect(
        string? actionId = null,
        IReadOnlyList<string>? initialConversations = null,
        bool? defaultToCurrentConversation = null,
        ConfirmationDialogObject? confirm = null,
        int? maxSelectedItems = null,
        ConversationFilterObject? filter = null,
        bool? focusOnLoad = null,
        PlainTextObject? placeholder = null)
        : base(actionId, placeholder, confirm, maxSelectedItems)
    {
        InitialConversations = initialConversations;
        DefaultToCurrentConversation = defaultToCurrentConversation;
        Filter = filter;
        FocusOnLoad = focusOnLoad;
    }

    public override string Type => "multi_conversations_select";

    [JsonPropertyName("initial_conversations")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? InitialConversations
    {
        get;
        init
        {
            value = Freeze(value);
            ValidateInitialSelectionCount(value?.Count, MaxSelectedItems);
            field = value;
        }
    }

    protected override int? InitialSelectionCount => InitialConversations?.Count;

    [JsonPropertyName("default_to_current_conversation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? DefaultToCurrentConversation { get; init; }

    [JsonPropertyName("filter")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ConversationFilterObject? Filter { get; init; }

    [JsonPropertyName("focus_on_load")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FocusOnLoad { get; init; }

    public MultiConversationsSelect WithInitialConversations(IEnumerable<string?>? initialConversations)
    {
        return this with { InitialConversations = initialConversations.WhereNotNull() };
    }

    public MultiConversationsSelect WithInitialConversations(params string?[]? initialConversations)
    {
        return WithInitialConversations((IEnumerable<string?>?)initialConversations);
    }

    public MultiConversationsSelect WithDefaultToCurrentConversation(bool? defaultToCurrentConversation = true)
    {
        return this with { DefaultToCurrentConversation = defaultToCurrentConversation };
    }

    public MultiConversationsSelect WithFilter(ConversationFilterObject? filter) => this with { Filter = filter };

    public MultiConversationsSelect WithFocusOnLoad(bool? focusOnLoad = true)
    {
        return this with { FocusOnLoad = focusOnLoad };
    }
}