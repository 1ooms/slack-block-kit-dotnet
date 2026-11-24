using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents an interactive button element that allows users a direct path to performing basic actions.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/button-element">Slack Button Element Documentation</seealso>
public record ButtonElement : ActionElement, IActionsElement, ISectionElement
{
    private const int MaxValueLength = 2000;
    private const int MaxUrlLength = 3000;
    private const int MaxAccessibilityLabelLength = 75;
    private const int MaxTextLength = 75;

    [JsonConstructor]
    public ButtonElement(
        PlainTextObject text,
        string? actionId = null,
        string? value = null,
        string? url = null,
        ButtonStyle? style = null,
        ConfirmationDialogObject? confirm = null,
        string? accessibilityLabel = null)
    {
        Text = text;
        ActionId = actionId;
        Value = value;
        Url = url;
        Style = style;
        Confirm = confirm;
        AccessibilityLabel = accessibilityLabel;
    }

    public ButtonElement(string text, string? actionId = null, string? value = null, ButtonStyle? style = null)
        : this(new PlainTextObject(text), actionId, value, null, style)
    {
    }

    public override string Type => "button";

    [JsonPropertyName("text")]
    public PlainTextObject Text
    {
        get;
        init => field = ThrowIfNullOrExceedsLength(value, MaxTextLength);
    }

    public ButtonElement WithText(string text) => this with { Text = new PlainTextObject(text) };
    
    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url
    {
        get;
        init => field = ThrowIfEmptyOrExceedsLength(value, MaxUrlLength);
    }

    public ButtonElement WithUrl(string? url) => this with { Url = url };

    [JsonPropertyName("value")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Value
    {
        get;
        init => field = ThrowIfEmptyOrExceedsLength(value, MaxValueLength);
    }

    public ButtonElement WithValue(string? value) => this with { Value = value };

    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ButtonStyle? Style { get; init; }

    public ButtonElement WithStyle(ButtonStyle? style) => this with { Style = style };

    public ButtonElement Primary() => WithStyle(ButtonStyle.Primary);

    public ButtonElement Danger() => WithStyle(ButtonStyle.Danger);

    [JsonPropertyName("confirm")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ConfirmationDialogObject? Confirm { get; init; }

    public ButtonElement WithConfirm(ConfirmationDialogObject? confirm) => this with { Confirm = confirm };

    public ButtonElement WithConfirm(string title, string text, string confirm = "Confirm", string deny = "Cancel",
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

    public ButtonElement WithAccessibilityLabel(string? label) => this with { AccessibilityLabel = label };
}

/// <summary>
/// Specifies the visual style of a button element.
/// </summary>
public enum ButtonStyle
{
    Primary,
    Danger
}
