using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.Elements;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents a section block (<c>type: "section"</c>) that displays text, two-column fields, and an optional accessory element.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/section-block">Slack Section Block Documentation</seealso>
public record SectionBlock : Block, IMessageBlock, IModalBlock, IHomeBlock,
    IContainerChildBlock, ILayoutChildBlock, ILayoutFallbackBlock
{
    private const int MaxTextLength = 3000;
    private const int MaxFields = 10;
    private const int MaxFieldLength = 2000;

    [JsonConstructor]
    public SectionBlock(
        TextObject? text = null,
        IReadOnlyList<TextObject>? fields = null,
        ISectionElement? accessory = null,
        bool? expand = null,
        string? blockId = null)
    {
        ValidateContent(text, fields);

        if (text != null) Text = text;
        if (fields != null) Fields = fields;
        Accessory = accessory;
        Expand = expand;
        BlockId = blockId;
    }

    public SectionBlock(string markdownText, ISectionElement? accessory = null, string? blockId = null)
        : this(new MarkdownTextObject(markdownText), null, accessory, null, blockId)
    {
    }

    public override string Type => "section";

    /// <remarks>
    /// At least one of <see cref="Text"/> or <see cref="Fields"/> must be set; both may be set.
    /// </remarks>
    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TextObject? Text
    {
        get;
        init
        {
            ThrowIfExceedsLength(value, MaxTextLength);
            ValidateContent(value, Fields);
            field = value;
        }
    }

    /// <remarks>
    /// At least one of <see cref="Text"/> or <see cref="Fields"/> must be set; both may be set.
    /// </remarks>
    [JsonPropertyName("fields")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TextObject>? Fields
    {
        get;
        init
        {
            value = Freeze(value);
            if (value != null)
            {
                ThrowIfEmptyOrExceedsCount(value, MaxFields);

                foreach (var text in value)
                {
                    ThrowIfExceedsLength(text, MaxFieldLength);
                }
            }

            ValidateContent(Text, value);
            field = value;
        }
    }

    [JsonPropertyName("accessory")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ISectionElement? Accessory { get; init; }

    [JsonPropertyName("expand")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Expand { get; init; }

    public SectionBlock WithText(TextObject? text) => this with { Text = text };

    public SectionBlock WithText(string markdownText) => WithText(new MarkdownTextObject(markdownText));

    public SectionBlock WithPlainText(string text, bool? emoji = null) => WithText(new PlainTextObject(text, emoji));

    public SectionBlock WithFields(IEnumerable<TextObject?>? fields) => this with { Fields = fields.WhereNotNull() };

    public SectionBlock WithFields(params TextObject?[]? fields)
    {
        return WithFields((IEnumerable<TextObject?>?)fields);
    }

    public SectionBlock WithFields(params string[] markdownFields)
    {
        return WithFields(markdownFields.Select(TextObject (field) => new MarkdownTextObject(field)));
    }

    public SectionBlock WithAccessory(ISectionElement? accessory) => this with { Accessory = accessory };

    public SectionBlock WithExpand(bool? expand = true) => this with { Expand = expand };

    private static void ValidateContent(TextObject? text, IReadOnlyList<TextObject>? fields)
    {
        if (text == null && (fields == null || fields.Count == 0))
            throw new ArgumentException("Either text or fields must be provided for SectionBlock.");
    }
}