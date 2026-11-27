using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.CompositionObjects.TextObjects;
using SlackBlockKit.Models.Elements;
using SlackBlockKit.Models.Elements.MultiSelectMenu;
using SlackBlockKit.Models.Elements.SelectMenu;

namespace SlackBlockKit;

/// <summary>
/// Creates the interactive Block Kit elements, e.g. <c>Elements.Button("Approve", "approve").Primary()</c>.
/// <see cref="RichText"/> creates the elements inside a rich text block.
/// </summary>
/// <remarks>
/// The methods that take <c>params</c> options skip <c>null</c> options. Elements that Slack doesn't allow without
/// options, such as checkboxes and static selects, throw an <see cref="ArgumentException"/> when they contain no options.
/// </remarks>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements">Slack Block Elements Documentation</seealso>
public static partial class Elements
{
    // Select and multi-select
    
    public static ChannelsSelect ChannelsSelect(string actionId, string placeholder)
    {
        return new ChannelsSelect(actionId, placeholder: placeholder);
    }

    public static MultiChannelsSelect MultiChannelsSelect(string actionId, string placeholder)
    {
        return new MultiChannelsSelect(actionId, placeholder: placeholder);
    }

    public static ConversationsSelect ConversationsSelect(string actionId, string placeholder)
    {
        return new ConversationsSelect(actionId, placeholder: placeholder);
    }

    public static MultiConversationsSelect MultiConversationsSelect(string actionId, string placeholder)
    {
        return new MultiConversationsSelect(actionId, placeholder: placeholder);
    }

    public static ExternalSelect ExternalSelect(string actionId, string placeholder)
    {
        return new ExternalSelect(actionId, placeholder: placeholder);
    }

    public static MultiExternalSelect MultiExternalSelect(string actionId, string placeholder)
    {
        return new MultiExternalSelect(actionId, placeholder: placeholder);
    }

    public static StaticSelect StaticSelect(string actionId, string placeholder,
        params PlainTextOptionObject?[] options)
    {
        return new StaticSelect(actionId, options.WhereNotNull(), placeholder: placeholder);
    }

    public static StaticSelect StaticSelect(string actionId, string placeholder,
        IEnumerable<OptionGroupObject?> optionGroups)
    {
        return new StaticSelect(actionId, optionGroups: optionGroups.WhereNotNull(), placeholder: placeholder);
    }

    public static MultiStaticSelect MultiStaticSelect(string actionId, string placeholder,
        params PlainTextOptionObject?[] options)
    {
        return new MultiStaticSelect(actionId, options.WhereNotNull(), placeholder: placeholder);
    }

    public static MultiStaticSelect MultiStaticSelect(string actionId, string placeholder,
        IEnumerable<OptionGroupObject?> optionGroups)
    {
        return new MultiStaticSelect(actionId, optionGroups: optionGroups.WhereNotNull(), placeholder: placeholder);
    }

    public static UsersSelect UsersSelect(string actionId, string placeholder)
    {
        return new UsersSelect(actionId, placeholder: placeholder);
    }

    public static MultiUsersSelect MultiUsersSelect(string actionId, string placeholder)
    {
        return new MultiUsersSelect(actionId, placeholder: placeholder);
    }

    // Other
    
    public static ButtonElement Button(string text, string? actionId = null)
    {
        return new ButtonElement(text, actionId);
    }

    public static CheckboxesElement Checkboxes(string actionId, params TextOptionObject?[] options)
    {
        return new CheckboxesElement(options.WhereNotNull(), actionId);
    }

    public static DatePickerElement DatePicker(string? actionId = null, string? placeholder = null)
    {
        return new DatePickerElement(actionId, placeholder: Plain(placeholder));
    }

    public static DateTimePickerElement DateTimePicker(string? actionId = null)
    {
        return new DateTimePickerElement(actionId);
    }

    public static EmailInputElement EmailInput(string? actionId = null)
    {
        return new EmailInputElement(actionId);
    }

    public static FeedbackButtonsElement FeedbackButtons(string actionId, FeedbackButtonObject positiveButton,
        FeedbackButtonObject negativeButton)
    {
        return new FeedbackButtonsElement(positiveButton, negativeButton, actionId);
    }

    public static FeedbackButtonsElement FeedbackButtons(string actionId, string positiveText, string positiveValue,
        string negativeText, string negativeValue)
    {
        return FeedbackButtons(actionId, new FeedbackButtonObject(positiveText, positiveValue),
            new FeedbackButtonObject(negativeText, negativeValue));
    }

    public static FileInputElement FileInput(string? actionId = null)
    {
        return new FileInputElement(actionId);
    }

    public static IconButtonElement IconButton(IconButtonIcon icon, string text, string? actionId = null)
    {
        return new IconButtonElement(icon, text, actionId);
    }

    public static ImageElement ImageFromSlackFile(string altText, SlackFileObject slackFile)
    {
        return ImageElement.FromSlackFile(altText, slackFile);
    }

    public static ImageElement ImageFromUrl(string altText, string imageUrl)
    {
        return ImageElement.FromImageUrl(altText, imageUrl);
    }

    public static NumberInputElement NumberInput(bool isDecimal = false, string? actionId = null)
    {
        return new NumberInputElement(isDecimal, actionId);
    }

    public static OverflowMenuElement Overflow(string actionId, params OverflowOptionObject?[] options)
    {
        return new OverflowMenuElement(options.WhereNotNull(), actionId);
    }

    public static PlainTextInputElement PlainTextInput(string? actionId = null, string? placeholder = null)
    {
        return new PlainTextInputElement(actionId, placeholder: Plain(placeholder));
    }

    public static RadioButtonGroupElement RadioButtonGroup(string actionId, params TextOptionObject?[] options)
    {
        return new RadioButtonGroupElement(options.WhereNotNull(), actionId);
    }

    public static RichTextInputElement RichTextInput(string? actionId = null)
    {
        return new RichTextInputElement(actionId);
    }

    public static TimePickerElement TimePicker(string? actionId = null)
    {
        return new TimePickerElement(actionId);
    }

    public static UrlInputElement UrlInput(string? actionId = null)
    {
        return new UrlInputElement(actionId);
    }

    public static UrlSourceElement UrlSource(string url, string text)
    {
        return new UrlSourceElement(url, text);
    }

    public static WorkflowButtonElement WorkflowButton(string text, WorkflowObject workflow, string actionId)
    {
        return new WorkflowButtonElement(text, workflow, actionId);
    }

    private static PlainTextObject? Plain(string? text) => text is null ? null : new PlainTextObject(text);
}
