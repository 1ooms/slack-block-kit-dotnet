using System.Globalization;
using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a time picker element that allows users to select a time of day from an interactive UI.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/time-picker-element">Slack Time Picker Element Documentation</seealso>
public record TimePickerElement : ActionElement, IActionsElement, IInputElement, ISectionElement
{
    private const int MaxPlaceholderLength = 150;

    public TimePickerElement(
        string? actionId = null,
        TimeOnly? initialTime = null,
        ConfirmationDialogObject? confirm = null,
        bool? focusOnLoad = null,
        PlainTextObject? placeholder = null,
        TimeZoneInfo? timezone = null)
    {
        ActionId = actionId;
        InitialTime = initialTime;
        Confirm = confirm;
        FocusOnLoad = focusOnLoad;
        Placeholder = placeholder;
        Timezone = timezone;
    }

    public override string Type => "timepicker";

    [JsonIgnore] public TimeOnly? InitialTime { get; init; }

    public TimePickerElement WithInitialTime(TimeOnly? initialTime) => this with { InitialTime = initialTime };

    [JsonPropertyName("initial_time")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonInclude]
    internal string? InitialTimeString
    {
        get => InitialTime?.ToString("HH:mm", CultureInfo.InvariantCulture);
        init => InitialTime = value != null ? TimeOnly.ParseExact(value, "HH:mm", CultureInfo.InvariantCulture) : null;
    }

    [JsonIgnore] public TimeZoneInfo? Timezone { get; init; }

    public TimePickerElement WithTimezone(TimeZoneInfo? timezone) => this with { Timezone = timezone };

    [JsonPropertyName("timezone")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonInclude]
    internal string? TimezoneString
    {
        get
        {
            if (Timezone == null)
            {
                return null;
            }

            if (Timezone.HasIanaId)
            {
                return Timezone.Id;
            }

            if (TimeZoneInfo.TryConvertWindowsIdToIanaId(Timezone.Id, out var ianaId))
            {
                return ianaId;
            }

            return Timezone.Id;
        }
        init => Timezone = value != null ? TimeZoneInfo.FindSystemTimeZoneById(value) : null;
    }

    [JsonPropertyName("confirm")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ConfirmationDialogObject? Confirm { get; init; }

    public TimePickerElement WithConfirm(ConfirmationDialogObject? confirm) => this with { Confirm = confirm };

    [JsonPropertyName("focus_on_load")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FocusOnLoad { get; init; }

    public TimePickerElement WithFocusOnLoad(bool? focusOnLoad = true) => this with { FocusOnLoad = focusOnLoad };

    [JsonPropertyName("placeholder")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PlainTextObject? Placeholder
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxPlaceholderLength);
    }

    public TimePickerElement WithPlaceholder(PlainTextObject? placeholder) => this with { Placeholder = placeholder };
}