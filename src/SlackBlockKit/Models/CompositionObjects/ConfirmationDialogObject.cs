using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit.Models.CompositionObjects;

/// <summary>
/// Specifies the button style for a confirmation dialog.
/// </summary>
public enum ConfirmationDialogStyle
{
    Primary,
    Danger
}

/// <summary>
/// Represents a confirmation dialog composition object that defines an alert dialog displayed before an action is taken.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/composition-objects/confirmation-dialog-object">Slack Confirmation Dialog Documentation</seealso>
public record ConfirmationDialogObject : CompositionObject
{
    private const int MaxTitleLength = 100;
    private const int MaxTextLength = 300;
    private const int MaxButtonTextLength = 30;

    [JsonConstructor]
    public ConfirmationDialogObject(
        PlainTextObject title,
        TextObject text,
        PlainTextObject confirm,
        PlainTextObject deny,
        ConfirmationDialogStyle? style = null)
    {
        Title = title;
        Text = text;
        Confirm = confirm;
        Deny = deny;
        Style = style;
    }

    public ConfirmationDialogObject(
        string title,
        string text,
        string confirm,
        string deny,
        ConfirmationDialogStyle? style = null)
        : this(new PlainTextObject(title), new PlainTextObject(text), new PlainTextObject(confirm),
            new PlainTextObject(deny), style)
    {
    }

    [JsonPropertyName("title")]
    public PlainTextObject Title
    {
        get;
        init => field = ThrowIfNullOrExceedsLength(value, MaxTitleLength);
    }

    public ConfirmationDialogObject WithTitle(PlainTextObject title) => this with { Title = title };

    [JsonPropertyName("text")]
    public TextObject Text
    {
        get;
        init => field = ThrowIfNullOrExceedsLength(value, MaxTextLength);
    }

    public ConfirmationDialogObject WithText(TextObject text) => this with { Text = text };

    [JsonPropertyName("confirm")]
    public PlainTextObject Confirm
    {
        get;
        init => field = ThrowIfNullOrExceedsLength(value, MaxButtonTextLength);
    }

    public ConfirmationDialogObject WithConfirm(PlainTextObject confirm) => this with { Confirm = confirm };

    [JsonPropertyName("deny")]
    public PlainTextObject Deny
    {
        get;
        init => field = ThrowIfNullOrExceedsLength(value, MaxButtonTextLength);
    }

    public ConfirmationDialogObject WithDeny(PlainTextObject deny) => this with { Deny = deny };

    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ConfirmationDialogStyle? Style { get; init; }

    public ConfirmationDialogObject WithStyle(ConfirmationDialogStyle? style) => this with { Style = style };
}