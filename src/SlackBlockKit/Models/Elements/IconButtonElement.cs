using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents the available icons for the icon button element. The `trash` icon is the only icon available at this time.
/// </summary>
public enum IconButtonIcon
{
    Trash
}

/// <summary>
/// Represents an icon button element used to perform contextual actions.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/icon-button-element">Slack Icon Button Element Documentation</seealso>
public record IconButtonElement : ActionElement, IContextActionsElement
{
    private const int MaxAccessibilityLabelLength = 75;

    public IconButtonElement(
        IconButtonIcon icon,
        PlainTextObject text,
        string? actionId = null,
        string? value = null,
        ConfirmationDialogObject? confirm = null,
        IReadOnlyList<string>? visibleToUserIds = null,
        string? accessibilityLabel = null)
    {
        Icon = icon;
        Text = text;
        ActionId = actionId;
        Value = value;
        Confirm = confirm;
        VisibleToUserIds = visibleToUserIds;
        AccessibilityLabel = accessibilityLabel;
    }

    public override string Type => "icon_button";

    [JsonPropertyName("icon")] public IconButtonIcon Icon { get; init; }

    public IconButtonElement WithIcon(IconButtonIcon icon) => this with { Icon = icon };

    [JsonPropertyName("text")]
    public PlainTextObject Text
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public IconButtonElement WithText(PlainTextObject text) => this with { Text = text };

    [JsonPropertyName("value")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Value
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    public IconButtonElement WithValue(string? value) => this with { Value = value };

    [JsonPropertyName("confirm")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ConfirmationDialogObject? Confirm { get; init; }

    public IconButtonElement WithConfirm(ConfirmationDialogObject? confirm) => this with { Confirm = confirm };

    public IconButtonElement WithConfirm(string title, string text, string confirm = "Confirm", string deny = "Cancel",
        ConfirmationDialogStyle? style = null)
    {
        return WithConfirm(new ConfirmationDialogObject(title, text, confirm, deny, style));
    }

    [JsonPropertyName("accessibility_label")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AccessibilityLabel
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxAccessibilityLabelLength);
    }

    public IconButtonElement WithAccessibilityLabel(string? accessibilityLabel)
    {
        return this with { AccessibilityLabel = accessibilityLabel };
    }

    [JsonPropertyName("visible_to_user_ids")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? VisibleToUserIds
    {
        get;
        init => field = Freeze(value);
    }

    public IconButtonElement WithVisibleToUserIds(IEnumerable<string?>? visibleToUserIds)
    {
        return this with { VisibleToUserIds = visibleToUserIds.WhereNotNull() };
    }

    public IconButtonElement WithVisibleToUserIds(params string?[]? visibleToUserIds)
    {
        return WithVisibleToUserIds((IEnumerable<string?>?)visibleToUserIds);
    }
}