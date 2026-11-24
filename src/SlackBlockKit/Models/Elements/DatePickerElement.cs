using System.Globalization;
using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a date picker element that allows users to select a date from a calendar-style UI.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/date-picker-element">Slack Date Picker Element Documentation</seealso>
public record DatePickerElement : ActionElement, IActionsElement, IInputElement, ISectionElement
{
    private const int MaxPlaceholderLength = 150;

    public DatePickerElement(
        string? actionId = null,
        DateOnly? initialDate = null,
        ConfirmationDialogObject? confirm = null,
        bool? focusOnLoad = null,
        PlainTextObject? placeholder = null)
    {
        ActionId = actionId;
        InitialDate = initialDate;
        Confirm = confirm;
        FocusOnLoad = focusOnLoad;
        Placeholder = placeholder;
    }

    public override string Type => "datepicker";

    [JsonIgnore] public DateOnly? InitialDate { get; init; }

    public DatePickerElement WithInitialDate(DateOnly? initialDate) => this with { InitialDate = initialDate };

    [JsonPropertyName("initial_date")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonInclude]
    internal string? InitialDateString
    {
        get => InitialDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        init => InitialDate =
            value != null ? DateOnly.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture) : null;
    }

    [JsonPropertyName("confirm")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ConfirmationDialogObject? Confirm { get; init; }

    public DatePickerElement WithConfirm(ConfirmationDialogObject? confirm) => this with { Confirm = confirm };

    [JsonPropertyName("focus_on_load")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FocusOnLoad { get; init; }

    public DatePickerElement WithFocusOnLoad(bool? focusOnLoad = true) => this with { FocusOnLoad = focusOnLoad };

    [JsonPropertyName("placeholder")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PlainTextObject? Placeholder
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxPlaceholderLength);
    }

    public DatePickerElement WithPlaceholder(PlainTextObject? placeholder) => this with { Placeholder = placeholder };
}