using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents an email input element that allows users to enter an email address into a single-line field.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/email-input-element">Slack Email Input Element Documentation</seealso>
public partial record EmailInputElement : ActionElement, IInputElement
{
    private const int MaxPlaceholderLength = 150;

    private const string EmailPattern = @"^[\w.+-]+@([\w-]+\.)+[\w-]{2,}$";

    public EmailInputElement(
        string? actionId = null,
        string? initialValue = null,
        DispatchActionConfigurationObject? dispatchActionConfig = null,
        bool? focusOnLoad = null,
        PlainTextObject? placeholder = null)
    {
        ActionId = actionId;
        InitialValue = initialValue;
        DispatchActionConfig = dispatchActionConfig;
        FocusOnLoad = focusOnLoad;
        Placeholder = placeholder;
    }

    public override string Type => "email_text_input";

    [JsonPropertyName("initial_value")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? InitialValue
    {
        get;
        init
        {
            if (value != null && !EmailRegex().IsMatch(value))
                throw new ArgumentException(
                    $"Invalid Email '{value}'. Email must match regex pattern '{EmailPattern}'.",
                    nameof(value));
            field = value;
        }
    }

    public EmailInputElement WithInitialValue(string? initialValue) => this with { InitialValue = initialValue };

    [JsonPropertyName("dispatch_action_config")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DispatchActionConfigurationObject? DispatchActionConfig { get; init; }

    public EmailInputElement WithDispatchActionConfig(DispatchActionConfigurationObject? dispatchActionConfig)
    {
        return this with { DispatchActionConfig = dispatchActionConfig };
    }

    [JsonPropertyName("focus_on_load")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FocusOnLoad { get; init; }

    public EmailInputElement WithFocusOnLoad(bool? focusOnLoad = true) => this with { FocusOnLoad = focusOnLoad };

    [JsonPropertyName("placeholder")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PlainTextObject? Placeholder
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxPlaceholderLength);
    }

    public EmailInputElement WithPlaceholder(PlainTextObject? placeholder) => this with { Placeholder = placeholder };

    [GeneratedRegex(EmailPattern)]
    private static partial Regex EmailRegex();
}