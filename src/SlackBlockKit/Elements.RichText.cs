using SlackBlockKit.Models.Elements;
using SlackBlockKit.Models.Elements.RichText;

namespace SlackBlockKit;

public static partial class Elements
{
    /// <summary>
    /// Creates the elements inside a rich text block, e.g.
    /// <c>Elements.RichText.Section(Elements.RichText.Text("Deployed by "), Elements.RichText.User("U123"))</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The methods that take <c>params</c> skip <c>null</c> items.
    /// </para>
    /// </remarks>
    /// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/rich-text-block">Slack Rich Text Block Documentation</seealso>
    public static class RichText
    {
        // RichText containers
        
        public static RichTextListElement List(params RichTextSectionElement?[] items)
        {
            return new RichTextListElement(items.WhereNotNull());
        }

        public static RichTextListElement List(RichTextListStyle style, params RichTextSectionElement?[] items)
        {
            return new RichTextListElement(items.WhereNotNull(), style);
        }

        public static RichTextPreformattedElement Preformatted(params IRichTextPreformattedSubElement?[] elements)
        {
            return new RichTextPreformattedElement(elements.WhereNotNull());
        }

        public static RichTextQuoteElement Quote(params IRichTextSubElement?[] elements)
        {
            return new RichTextQuoteElement(elements.WhereNotNull());
        }

        public static RichTextSectionElement Section(params IRichTextSubElement?[] elements)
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
    }
}
