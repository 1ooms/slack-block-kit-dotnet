using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Elements.RichText;

/// <summary>
/// Marks an element as a top-level rich text block element (section, list, preformatted, or quote).
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/rich-text-block">Slack Rich Text Block Documentation</seealso>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(RichTextSectionElement), "rich_text_section")]
[JsonDerivedType(typeof(RichTextListElement), "rich_text_list")]
[JsonDerivedType(typeof(RichTextPreformattedElement), "rich_text_preformatted")]
[JsonDerivedType(typeof(RichTextQuoteElement), "rich_text_quote")]
public abstract record RichTextElement
{
    [JsonIgnore] public abstract string Type { get; }
}

/// <summary>
/// Marks an element as valid for inclusion within a rich text section, list, or quote block element.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/rich-text-block">Slack Rich Text Block Documentation</seealso>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(AttachmentMentionElement), "attachment_mention")]
[JsonDerivedType(typeof(BroadcastElement), "broadcast")]
[JsonDerivedType(typeof(CanvasElement), "canvas")]
[JsonDerivedType(typeof(CanvasMessageUnfurlElement), "canvas_message_unfurl")]
[JsonDerivedType(typeof(CanvasUserMentionElement), "canvas_user_mention")]
[JsonDerivedType(typeof(ChannelElement), "channel")]
[JsonDerivedType(typeof(CitationElement), "citation")]
[JsonDerivedType(typeof(ColorElement), "color")]
[JsonDerivedType(typeof(DateElement), "date")]
[JsonDerivedType(typeof(EmojiElement), "emoji")]
[JsonDerivedType(typeof(FileElement), "file")]
[JsonDerivedType(typeof(LinkElement), "link")]
[JsonDerivedType(typeof(ListRecordElement), "list_record")]
[JsonDerivedType(typeof(MessageMentionElement), "message_mention")]
[JsonDerivedType(typeof(SalesforceDataFieldElement), "salesforce_data_field")]
[JsonDerivedType(typeof(TagElement), "tag")]
[JsonDerivedType(typeof(TeamElement), "team")]
[JsonDerivedType(typeof(TextElement), "text")]
[JsonDerivedType(typeof(UserElement), "user")]
[JsonDerivedType(typeof(UsergroupElement), "usergroup")]
[JsonDerivedType(typeof(WorkObjectMentionElement), "work_object_mention")]
[JsonDerivedType(typeof(WorkflowMentionElement), "workflow_mention")]
public interface IRichTextSubElement
{
    [JsonIgnore] string Type { get; }
}

/// <summary>
/// Marks an element as valid for inclusion within a rich text preformatted code element.
/// In Slack Block Kit, preformatted code blocks only permit text and link sub-elements.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/rich-text-preformatted-element">Slack Rich Text Preformatted Element Documentation</seealso>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(TextElement), "text")]
[JsonDerivedType(typeof(LinkElement), "link")]
public interface IRichTextPreformattedSubElement : IRichTextSubElement;