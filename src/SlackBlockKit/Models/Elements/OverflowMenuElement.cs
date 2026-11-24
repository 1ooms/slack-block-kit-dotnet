using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents an overflow menu element that allows users to press a button to view a list of options.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/overflow-menu-element">Slack Overflow Menu Element Documentation</seealso>
public record OverflowMenuElement : ActionElement, IActionsElement, ISectionElement
{
    private const int MaxOptions = 5;

    public OverflowMenuElement(
        IReadOnlyList<OverflowOptionObject> options,
        string? actionId = null,
        ConfirmationDialogObject? confirm = null)
    {
        Options = options;
        ActionId = actionId;
        Confirm = confirm;
    }

    public override string Type => "overflow";

    [JsonPropertyName("options")]
    public IReadOnlyList<OverflowOptionObject> Options
    {
        get;
        init => field = ThrowIfNullOrEmptyOrExceedsCount(Freeze(value), MaxOptions);
    }

    public OverflowMenuElement WithOptions(IEnumerable<OverflowOptionObject?> options)
    {
        return this with { Options = options.WhereNotNull() };
    }

    public OverflowMenuElement WithOptions(params OverflowOptionObject?[] options)
    {
        return WithOptions((IEnumerable<OverflowOptionObject?>)options);
    }

    [JsonPropertyName("confirm")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ConfirmationDialogObject? Confirm { get; init; }

    public OverflowMenuElement WithConfirm(ConfirmationDialogObject? confirm) => this with { Confirm = confirm };

    public OverflowMenuElement WithConfirm(string title, string text, string confirm = "Confirm",
        string deny = "Cancel",
        ConfirmationDialogStyle? style = null)
    {
        return WithConfirm(new ConfirmationDialogObject(title, text, confirm, deny, style));
    }
}