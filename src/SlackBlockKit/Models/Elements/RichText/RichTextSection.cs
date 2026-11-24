using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Elements.RichText;

/// <summary>
/// Represents a rich text section element that contains inline rich text elements.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/rich-text-section-element">Slack Rich Text Section Element Documentation</seealso>
public record RichTextSectionElement : RichTextElement
{
    [JsonConstructor]
    public RichTextSectionElement(IReadOnlyList<IRichTextSubElement> elements)
    {
        Elements = elements;
    }

    public RichTextSectionElement(params IRichTextSubElement[] elements)
        : this(elements.ToList())
    {
    }

    [JsonPropertyName("elements")]
    public IReadOnlyList<IRichTextSubElement> Elements
    {
        get;
        init => field = ThrowIfNull(Freeze(value));
    }

    public RichTextSectionElement WithElements(IEnumerable<IRichTextSubElement?> elements)
    {
        return this with { Elements = elements.WhereNotNull() };
    }

    public RichTextSectionElement WithElements(params IRichTextSubElement?[] elements)
    {
        return WithElements((IEnumerable<IRichTextSubElement?>)elements);
    }

    public override string Type => "rich_text_section";

    public RichTextSectionElement Add(params IRichTextSubElement?[] elements)
    {
        return this with { Elements = [..Elements, ..elements.WhereNotNull()] };
    }
}