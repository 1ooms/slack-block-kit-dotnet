using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a datetime picker element that allows users to select both a date and a time of day.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/datetime-picker-element">Slack Datetime Picker Element Documentation</seealso>
public record DateTimePickerElement : ActionElement, IActionsElement, IInputElement, IFocusableElement
{
    public DateTimePickerElement(
        string? actionId = null,
        DateTimeOffset? initialDateTime = null,
        ConfirmationDialogObject? confirm = null,
        bool? focusOnLoad = null)
    {
        ActionId = actionId;
        InitialDateTime = initialDateTime;
        Confirm = confirm;
        FocusOnLoad = focusOnLoad;
    }

    public override string Type => "datetimepicker";

    [JsonIgnore] public DateTimeOffset? InitialDateTime { get; init; }

    [JsonPropertyName("initial_date_time")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonInclude]
    internal long? InitialDateTimeSeconds
    {
        get => InitialDateTime?.ToUnixTimeSeconds();
        init => InitialDateTime = value.HasValue ? DateTimeOffset.FromUnixTimeSeconds(value.Value) : null;
    }

    [JsonPropertyName("confirm")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ConfirmationDialogObject? Confirm { get; init; }

    [JsonPropertyName("focus_on_load")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FocusOnLoad { get; init; }

    public DateTimePickerElement WithInitialDateTime(DateTimeOffset? initialDateTime)
    {
        return this with { InitialDateTime = initialDateTime };
    }

    public DateTimePickerElement WithConfirm(ConfirmationDialogObject? confirm) => this with { Confirm = confirm };

    public DateTimePickerElement WithFocusOnLoad(bool? focusOnLoad = true) => this with { FocusOnLoad = focusOnLoad };
}