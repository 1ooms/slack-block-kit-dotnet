using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Elements.RichText;

/// <summary>
/// Represents a rich text quote element that displays a block quote.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/rich-text-quote-element">Slack Rich Text Quote Element Documentation</seealso>
public record RichTextQuoteElement : RichTextElement
{
    [JsonConstructor]
    public RichTextQuoteElement(IReadOnlyList<IRichTextSubElement> elements, bool? border = null)
    {
        Elements = elements;
        Border = border;
    }

    public RichTextQuoteElement(params IRichTextSubElement[] elements)
        : this(elements.ToList())
    {
    }

    [JsonPropertyName("elements")]
    public IReadOnlyList<IRichTextSubElement> Elements
    {
        get;
        init => field = ThrowIfNull(Freeze(value));
    }

    public RichTextQuoteElement WithElements(IEnumerable<IRichTextSubElement?> elements)
    {
        return this with { Elements = elements.WhereNotNull() };
    }

    public RichTextQuoteElement WithElements(params IRichTextSubElement?[] elements)
    {
        return WithElements((IEnumerable<IRichTextSubElement?>)elements);
    }

    [JsonIgnore] public bool? Border { get; init; }

    public RichTextQuoteElement WithBorder(bool? border = true) => this with { Border = border };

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

    public override string Type => "rich_text_quote";

    public RichTextQuoteElement Add(params IRichTextSubElement?[] elements)
    {
        return this with { Elements = [..Elements, ..elements.WhereNotNull()] };
    }
}