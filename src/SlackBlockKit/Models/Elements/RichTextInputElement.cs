using System.Text.Json.Serialization;
using SlackBlockKit.Models.Blocks;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a rich text input element that allows users to enter formatted text in a WYSIWYG composer.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/rich-text-input-element">Slack Rich Text Input Element Documentation</seealso>
public record RichTextInputElement : ActionElement, IActionsElement, IInputElement
{
    private const int MaxPlaceholderLength = 150;
    private const int MinMinAndMaxLines = 1;
    private const int MaxMinAndMaxLines = 100;

    public RichTextInputElement(
        string? actionId = null,
        RichTextBlock? initialValue = null,
        DispatchActionConfigurationObject? dispatchActionConfig = null,
        bool? focusOnLoad = null,
        PlainTextObject? placeholder = null,
        int? minLines = null,
        int? maxLines = null)
    {
        ActionId = actionId;
        InitialValue = initialValue;
        DispatchActionConfig = dispatchActionConfig;
        FocusOnLoad = focusOnLoad;
        Placeholder = placeholder;
        MinLines = minLines;
        MaxLines = maxLines;
    }

    public override string Type => "rich_text_input";

    [JsonPropertyName("placeholder")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PlainTextObject? Placeholder
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxPlaceholderLength);
    }

    public RichTextInputElement WithPlaceholder(PlainTextObject? placeholder)
    {
        return this with { Placeholder = placeholder };
    }

    [JsonPropertyName("initial_value")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextBlock? InitialValue { get; init; }

    public RichTextInputElement WithInitialValue(RichTextBlock? initialValue)
    {
        return this with { InitialValue = initialValue };
    }

    [JsonPropertyName("dispatch_action_config")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DispatchActionConfigurationObject? DispatchActionConfig { get; init; }

    public RichTextInputElement WithDispatchActionConfig(DispatchActionConfigurationObject? dispatchActionConfig)
    {
        return this with { DispatchActionConfig = dispatchActionConfig };
    }

    [JsonPropertyName("focus_on_load")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FocusOnLoad { get; init; }

    public RichTextInputElement WithFocusOnLoad(bool? focusOnLoad = true) => this with { FocusOnLoad = focusOnLoad };

    /// <remarks>
    /// Deliberately not validated against <see cref="MaxLines"/>:
    /// the Slack API accepts a minimum number of lines greater than the maximum number of lines.
    /// </remarks>
    [JsonPropertyName("min_lines")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MinLines
    {
        get;
        init
        {
            if (value < MinMinAndMaxLines || value > MaxMinAndMaxLines)
                throw new ArgumentException(
                    $"MinLines must be between {MinMinAndMaxLines} and {MaxMinAndMaxLines} lines.", nameof(value));
            field = value;
        }
    }

    public RichTextInputElement WithMinLines(int? minLines) => this with { MinLines = minLines };

    /// <remarks>
    /// Deliberately not validated against <see cref="MinLines"/>:
    /// the Slack API accepts a minimum number of lines greater than the maximum number of lines.
    /// </remarks>
    [JsonPropertyName("max_lines")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MaxLines
    {
        get;
        init
        {
            if (value < MinMinAndMaxLines || value > MaxMinAndMaxLines)
                throw new ArgumentException(
                    $"MaxLines must be between {MinMinAndMaxLines} and {MaxMinAndMaxLines} lines.", nameof(value));
            field = value;
        }
    }

    public RichTextInputElement WithMaxLines(int? maxLines) => this with { MaxLines = maxLines };
}