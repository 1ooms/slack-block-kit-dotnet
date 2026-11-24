using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Elements.RichText;

public enum RichTextListStyle
{
    Bullet,
    Ordered
}

/// <summary>
/// Represents a rich text list element that displays an ordered or bulleted list of rich text items.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/rich-text-list-element">Slack Rich Text List Element Documentation</seealso>
public record RichTextListElement : RichTextElement
{
    private const int MinIndent = 0;
    private const int MaxIndent = 8;

    [JsonConstructor]
    public RichTextListElement(
        IReadOnlyList<RichTextSectionElement> elements,
        RichTextListStyle style = RichTextListStyle.Bullet,
        int? indent = null,
        int? offset = null,
        bool? border = null)
    {
        Elements = elements;
        Style = style;
        Indent = indent;
        Offset = offset;
        Border = border;
    }

    public RichTextListElement(RichTextListStyle style, params RichTextSectionElement[] elements)
        : this(elements.ToList(), style)
    {
    }

    public RichTextListElement(params RichTextSectionElement[] elements)
        : this(elements.ToList())
    {
    }

    [JsonPropertyName("style")] public RichTextListStyle Style { get; init; }

    public RichTextListElement WithStyle(RichTextListStyle style) => this with { Style = style };

    [JsonPropertyName("elements")]
    public IReadOnlyList<RichTextSectionElement> Elements
    {
        get;
        init => field = ThrowIfNull(Freeze(value));
    }

    public RichTextListElement WithElements(IEnumerable<RichTextSectionElement?> elements)
    {
        return this with { Elements = elements.WhereNotNull() };
    }

    public RichTextListElement WithElements(params RichTextSectionElement?[] elements)
    {
        return WithElements((IEnumerable<RichTextSectionElement?>)elements);
    }

    /// <remarks>
    /// Must be between 0 and 8. This is not mentioned in the Slack Block Kit documentation.
    /// </remarks>
    [JsonPropertyName("indent")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Indent
    {
        get;
        init => field = ThrowIfNotBetween(value, MinIndent, MaxIndent);
    }

    public RichTextListElement WithIndent(int? indent) => this with { Indent = indent };

    /// <remarks>
    /// Must be positive.
    /// This property doesn't seem to work correctly in the Slack API (13/11/2026).
    /// </remarks>
    [JsonPropertyName("offset")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Offset
    {
        get;
        init => field = ThrowIfNegative(value);
    }

    public RichTextListElement WithOffset(int? offset) => this with { Offset = offset };

    [JsonIgnore] public bool? Border { get; init; }

    public RichTextListElement WithBorder(bool? border = true) => this with { Border = border };

    /// <summary>
    /// <see cref="Border"/> as <c>0</c> or <c>1</c>, which is how Slack represents it.
    /// </summary>
    [JsonPropertyName("border")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonInclude]
    internal int? BorderInt
    {
        get => Border.HasValue ? Convert.ToInt32(Border.Value) : null;
        init => Border = value.HasValue ? Convert.ToBoolean(value.Value) : null;
    }

    public override string Type => "rich_text_list";
}