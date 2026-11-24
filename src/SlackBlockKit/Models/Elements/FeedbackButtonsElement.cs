using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents feedback buttons that allow users to indicate positive or negative feedback.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/feedback-buttons-element">Slack Feedback Buttons Element Documentation</seealso>
public record FeedbackButtonsElement : ActionElement, IContextActionsElement
{
    public FeedbackButtonsElement(
        FeedbackButtonObject positiveButton,
        FeedbackButtonObject negativeButton,
        string? actionId = null)
    {
        PositiveButton = positiveButton;
        NegativeButton = negativeButton;
        ActionId = actionId;
    }

    public override string Type => "feedback_buttons";

    [JsonPropertyName("positive_button")]
    public FeedbackButtonObject PositiveButton
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public FeedbackButtonsElement WithPositiveButton(FeedbackButtonObject positiveButton)
    {
        return this with { PositiveButton = positiveButton };
    }

    [JsonPropertyName("negative_button")]
    public FeedbackButtonObject NegativeButton
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public FeedbackButtonsElement WithNegativeButton(FeedbackButtonObject negativeButton)
    {
        return this with { NegativeButton = negativeButton };
    }
}

/// <summary>
/// Represents an individual button configuration within a feedback buttons element.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/feedback-buttons-element">Slack Feedback Buttons Element Documentation</seealso>
public record FeedbackButtonObject
{
    private const int MaxTextLength = 75;
    private const int MaxValueLength = 2000;
    private const int MaxAccessibilityLabelLength = 75;

    [JsonConstructor]
    public FeedbackButtonObject(PlainTextObject text, string value, string? accessibilityLabel = null)
    {
        Text = text;
        Value = value;
        AccessibilityLabel = accessibilityLabel;
    }

    public FeedbackButtonObject(string text, string value, string? accessibilityLabel = null)
        : this(new PlainTextObject(text), value, accessibilityLabel)
    {
    }

    [JsonPropertyName("text")]
    public PlainTextObject Text
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value);
            ThrowIfExceedsLength(value.Text, MaxTextLength);
            field = value;
        }
    }

    public FeedbackButtonObject WithText(PlainTextObject text) => this with { Text = text };

    [JsonPropertyName("value")]
    public string Value
    {
        get;
        init => field = ThrowIfNullOrEmptyOrExceedsLength(value, MaxValueLength);
    }

    public FeedbackButtonObject WithValue(string value) => this with { Value = value };

    [JsonPropertyName("accessibility_label")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AccessibilityLabel
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxAccessibilityLabelLength);
    }

    public FeedbackButtonObject WithAccessibilityLabel(string? accessibilityLabel)
    {
        return this with { AccessibilityLabel = accessibilityLabel };
    }
}