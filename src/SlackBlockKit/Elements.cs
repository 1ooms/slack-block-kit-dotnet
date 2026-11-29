using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.Elements;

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
public static class Elements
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

    // RichText containers

    public static RichTextListElement RichTextList(params RichTextSectionElement?[] items)
    {
        return new RichTextListElement(items.WhereNotNull());
    }

    public static RichTextListElement RichTextList(RichTextListStyle style, params RichTextSectionElement?[] items)
    {
        return new RichTextListElement(items.WhereNotNull(), style);
    }

    public static RichTextPreformattedElement RichTextPreformatted(params IRichTextPreformattedSubElement?[] elements)
    {
        return new RichTextPreformattedElement(elements.WhereNotNull());
    }

    public static RichTextQuoteElement RichTextQuote(params IRichTextSubElement?[] elements)
    {
        return new RichTextQuoteElement(elements.WhereNotNull());
    }

    public static RichTextSectionElement RichTextSection(params IRichTextSubElement?[] elements)
    {
        return new RichTextSectionElement(elements.WhereNotNull());
    }

    // Rich Text sub elements

    public static AttachmentMentionElement AttachmentMention(string url)
    {
        return new AttachmentMentionElement(url);
    }

    public static BroadcastElement Broadcast(BroadcastRange range)
    {
        return new BroadcastElement(range);
    }

    public static CanvasElement Canvas(string fileId)
    {
        return new CanvasElement(fileId);
    }

    public static CanvasMessageUnfurlElement CanvasMessageUnfurl(string rootMessageTs, string rootMessageChannel)
    {
        return new CanvasMessageUnfurlElement(rootMessageTs, rootMessageChannel);
    }

    public static CanvasUserMentionElement CanvasUserMention(string userId)
    {
        return new CanvasUserMentionElement(userId);
    }

    public static ChannelElement Channel(string channelId)
    {
        return new ChannelElement(channelId);
    }

    public static CitationElement Citation(string url, string text, int index, CitationDetails details)
    {
        return new CitationElement(url, text, index, details);
    }

    public static ColorElement Color(string value)
    {
        return new ColorElement(value);
    }

    public static DateElement Date(DateTimeOffset dateTime, string format)
    {
        return new DateElement(dateTime, format);
    }

    public static EmojiElement Emoji(string name)
    {
        return new EmojiElement(name);
    }

    public static FileElement FileMention(string fileId)
    {
        return new FileElement(fileId);
    }

    public static LinkElement Link(string url, string? text = null)
    {
        return new LinkElement(url, text);
    }

    public static ListRecordElement ListRecord(string fileId)
    {
        return new ListRecordElement(fileId);
    }

    public static MessageMentionElement MessageMention(string channelId, string messageTs)
    {
        return new MessageMentionElement(channelId, messageTs);
    }

    public static SalesforceDataFieldElement SalesforceDataField(string salesforceRecordId)
    {
        return new SalesforceDataFieldElement(salesforceRecordId);
    }

    public static TagElement Tag(string text, TagColor? color = null)
    {
        return new TagElement(text, color);
    }

    public static TeamElement Team(string teamId)
    {
        return new TeamElement(teamId);
    }

    public static TextElement Text(string text, bool bold = false, bool italic = false, bool strike = false,
        bool code = false)
    {
        var style = bold || italic || strike || code
            ? new RichTextStyle(bold: True(bold), italic: True(italic), strike: True(strike), code: True(code))
            : null;
        return new TextElement(text, style);
    }

    public static UserElement User(string userId)
    {
        return new UserElement(userId);
    }

    public static UsergroupElement Usergroup(string usergroupId)
    {
        return new UsergroupElement(usergroupId);
    }

    public static WorkflowMentionElement WorkflowMention(string workflowId, string functionTriggerId, string text)
    {
        return new WorkflowMentionElement(workflowId, functionTriggerId, text);
    }

    public static WorkObjectMentionElement WorkObjectMention(string entityId, string appId, string text,
        string url)
    {
        return new WorkObjectMentionElement(entityId, appId, text, url);
    }

    private static bool? True(bool value) => value ? true : null;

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