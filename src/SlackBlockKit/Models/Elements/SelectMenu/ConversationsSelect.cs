using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit.Models.Elements.SelectMenu;

/// <summary>
/// Represents a select menu element that allows selecting from a list of public/private channels, DMs, or MPIMs.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/select-menu-element#conversations_select">Slack Conversations Select Menu Documentation</seealso>
public record ConversationsSelect : SelectMenuBase
{
    public ConversationsSelect(
        string? actionId = null,
        string? initialConversation = null,
        bool? defaultToCurrentConversation = null,
        ConfirmationDialogObject? confirm = null,
        bool? responseUrlEnabled = null,
        ConversationFilterObject? filter = null,
        bool? focusOnLoad = null,
        PlainTextObject? placeholder = null)
        : base(actionId, placeholder, confirm, focusOnLoad)
    {
        InitialConversation = initialConversation;
        DefaultToCurrentConversation = defaultToCurrentConversation;
        Filter = filter;
        ResponseUrlEnabled = responseUrlEnabled;
    }

    public override string Type => "conversations_select";

    [JsonPropertyName("initial_conversation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? InitialConversation { get; init; }

    public ConversationsSelect WithInitialConversation(string? initialConversation)
    {
        return this with { InitialConversation = initialConversation };
    }

    [JsonPropertyName("default_to_current_conversation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? DefaultToCurrentConversation { get; init; }

    public ConversationsSelect WithDefaultToCurrentConversation(bool? defaultToCurrentConversation = true)
    {
        return this with { DefaultToCurrentConversation = defaultToCurrentConversation };
    }

    [JsonPropertyName("filter")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ConversationFilterObject? Filter { get; init; }

    public ConversationsSelect WithFilter(ConversationFilterObject? filter) => this with { Filter = filter };

    [JsonPropertyName("response_url_enabled")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ResponseUrlEnabled { get; init; }

    public ConversationsSelect WithResponseUrlEnabled(bool? responseUrlEnabled = true)
    {
        return this with { ResponseUrlEnabled = responseUrlEnabled };
    }
}