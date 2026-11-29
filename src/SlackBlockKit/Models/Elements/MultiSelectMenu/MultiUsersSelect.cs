using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a multi-select menu element that allows selecting multiple workspace users.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/multi-select-menu-element#users_multi_select">Slack Multi-Select Menu Users Documentation</seealso>
public record MultiUsersSelect : MultiSelectMenuBase, IFocusableElement
{
    public MultiUsersSelect(
        string? actionId = null,
        IReadOnlyList<string>? initialUsers = null,
        ConfirmationDialogObject? confirm = null,
        int? maxSelectedItems = null,
        bool? focusOnLoad = null,
        PlainTextObject? placeholder = null)
        : base(actionId, placeholder, confirm, maxSelectedItems)
    {
        InitialUsers = initialUsers;
        FocusOnLoad = focusOnLoad;
    }

    public override string Type => "multi_users_select";

    [JsonPropertyName("initial_users")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? InitialUsers
    {
        get;
        init
        {
            value = Freeze(value);
            ValidateInitialSelectionCount(value?.Count, MaxSelectedItems);
            field = value;
        }
    }

    protected override int? InitialSelectionCount => InitialUsers?.Count;

    [JsonPropertyName("focus_on_load")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FocusOnLoad { get; init; }

    public MultiUsersSelect WithInitialUsers(IEnumerable<string?>? initialUsers)
    {
        return this with { InitialUsers = initialUsers.WhereNotNull() };
    }

    public MultiUsersSelect WithInitialUsers(params string?[]? initialUsers)
    {
        return WithInitialUsers((IEnumerable<string?>?)initialUsers);
    }

    public MultiUsersSelect WithFocusOnLoad(bool? focusOnLoad = true) => this with { FocusOnLoad = focusOnLoad };
}