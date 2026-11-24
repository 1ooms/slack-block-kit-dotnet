using System.Globalization;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a number input element that allows users to enter numeric data into a single-line field.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/number-input-element">Slack Number Input Element Documentation</seealso>
public partial record NumberInputElement : ActionElement, IInputElement
{
    private const int MaxPlaceholderLength = 150;

    [JsonConstructor]
    public NumberInputElement(
        bool isDecimalAllowed = false,
        string? actionId = null,
        string? initialValue = null,
        string? minValue = null,
        string? maxValue = null,
        DispatchActionConfigurationObject? dispatchActionConfig = null,
        bool? focusOnLoad = null,
        PlainTextObject? placeholder = null)
    {
        Validate(isDecimalAllowed, initialValue, minValue, maxValue);

        IsDecimalAllowed = isDecimalAllowed;
        ActionId = actionId;
        MinValue = minValue;
        MaxValue = maxValue;
        InitialValue = initialValue;
        DispatchActionConfig = dispatchActionConfig;
        FocusOnLoad = focusOnLoad;
        Placeholder = placeholder;
    }

    public override string Type => "number_input";

    [JsonPropertyName("is_decimal_allowed")]
    public bool IsDecimalAllowed
    {
        get;
        init
        {
            Validate(value, InitialValue, MinValue, MaxValue);
            field = value;
        }
    }

    public NumberInputElement WithIsDecimalAllowed(bool isDecimalAllowed)
    {
        return this with { IsDecimalAllowed = isDecimalAllowed };
    }

    [JsonPropertyName("initial_value")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? InitialValue
    {
        get;
        init
        {
            Validate(IsDecimalAllowed, value, MinValue, MaxValue);
            field = value;
        }
    }

    public NumberInputElement WithInitialValue(string? initialValue) => this with { InitialValue = initialValue };

    [JsonPropertyName("min_value")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? MinValue
    {
        get;
        init
        {
            Validate(IsDecimalAllowed, InitialValue, value, MaxValue);
            field = value;
        }
    }

    public NumberInputElement WithMinValue(string? minValue) => this with { MinValue = minValue };

    [JsonPropertyName("max_value")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? MaxValue
    {
        get;
        init
        {
            Validate(IsDecimalAllowed, InitialValue, MinValue, value);
            field = value;
        }
    }

    public NumberInputElement WithMaxValue(string? maxValue) => this with { MaxValue = maxValue };

    [JsonPropertyName("placeholder")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PlainTextObject? Placeholder
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxPlaceholderLength);
    }

    public NumberInputElement WithPlaceholder(PlainTextObject? placeholder) => this with { Placeholder = placeholder };

    [JsonPropertyName("dispatch_action_config")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DispatchActionConfigurationObject? DispatchActionConfig { get; init; }

    public NumberInputElement WithDispatchActionConfig(DispatchActionConfigurationObject? dispatchActionConfig)
    {
        return this with { DispatchActionConfig = dispatchActionConfig };
    }

    [JsonPropertyName("focus_on_load")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FocusOnLoad { get; init; }

    public NumberInputElement WithFocusOnLoad(bool? focusOnLoad = true) => this with { FocusOnLoad = focusOnLoad };

    [GeneratedRegex(@"^[+-]?\d+$")]
    private static partial Regex IntegerRegex();

    [GeneratedRegex(@"^[+-]?\d+(\.\d+)?$")]
    private static partial Regex NumberRegex();

    private static void Validate(bool isDecimalAllowed, string? initialValue, string? minValue, string? maxValue)
    {
        decimal? parsedInitial = null;
        decimal? parsedMin = null;
        decimal? parsedMax = null;

        if (initialValue != null)
            parsedInitial = ParseAndValidateNumber(initialValue, isDecimalAllowed, nameof(InitialValue));

        if (minValue != null)
            parsedMin = ParseAndValidateNumber(minValue, isDecimalAllowed, nameof(MinValue));

        if (maxValue != null)
            parsedMax = ParseAndValidateNumber(maxValue, isDecimalAllowed, nameof(MaxValue));

        if (parsedMin.HasValue && parsedMax.HasValue && parsedMin.Value >= parsedMax.Value)
            throw new ArgumentException("MinValue must be smaller than MaxValue.", nameof(MinValue));

        if (parsedInitial.HasValue)
        {
            if (parsedMin.HasValue && parsedInitial.Value < parsedMin.Value)
                throw new ArgumentException(
                    $"InitialValue ({initialValue}) cannot be smaller than MinValue ({minValue}).",
                    nameof(InitialValue));

            if (parsedMax.HasValue && parsedInitial.Value > parsedMax.Value)
                throw new ArgumentException(
                    $"InitialValue ({initialValue}) cannot be greater than MaxValue ({maxValue}).",
                    nameof(InitialValue));
        }
    }

    private static decimal ParseAndValidateNumber(string value, bool isDecimalAllowed, string propertyName)
    {
        if (!NumberRegex().IsMatch(value) || !decimal.TryParse(value,
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture,
                out var number))
            throw new ArgumentException($"{propertyName} must be a valid number.", propertyName);

        if (!isDecimalAllowed && !IntegerRegex().IsMatch(value))
            throw new ArgumentException($"{propertyName} cannot contain decimals when IsDecimalAllowed is false.",
                propertyName);

        return number;
    }
}