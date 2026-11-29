using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Abstract base class for all single-select menu elements in Slack Block Kit.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/select-menu-element">Slack Select Menu Documentation</seealso>
public abstract record SelectMenuBase : ActionElement, IActionsElement, IInputElement, ISectionElement,
    IFocusableElement
{
    private const int MaxPlaceholderLength = 150;

    protected SelectMenuBase(
        string? actionId = null,
        PlainTextObject? placeholder = null,
        ConfirmationDialogObject? confirm = null,
        bool? focusOnLoad = null)
    {
        ActionId = actionId;
        Placeholder = placeholder;
        Confirm = confirm;
        FocusOnLoad = focusOnLoad;
    }

    [JsonPropertyName("placeholder")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PlainTextObject? Placeholder
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxPlaceholderLength);
    }

    [JsonPropertyName("confirm")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ConfirmationDialogObject? Confirm { get; init; }

    [JsonPropertyName("focus_on_load")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FocusOnLoad { get; init; }
}