using System.Text.Json.Serialization;

namespace SlackBlockKit.Elements.RichText;

/// <summary>
/// Represents a rich text quote element that displays a block quote.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/rich-text-quote-element">Slack Rich Text Quote Element Documentation</seealso>
public class RichTextQuoteElement : RichTextElement
{
    [JsonConstructor]
    public RichTextQuoteElement(List<IRichTextSubElement> elements, bool? border = null)
    {
        Elements = elements;
        Border = border;
    }

    public RichTextQuoteElement(params IRichTextSubElement[] elements)
        : this(elements.ToList())
    {
    }

    [JsonPropertyName("elements")]
    public List<IRichTextSubElement> Elements
    {
        get;
        set => field = ThrowIfNull(value);
    }

    [JsonIgnore] public bool? Border { get; set; }

    /// <summary>
    /// <see cref="Border"/> as <c>0</c> or <c>1</c>, which is how Slack represents it.
    /// </summary>
    [JsonPropertyName("border")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonInclude]
    internal int? BorderInt
    {
        get => Border.HasValue ? Convert.ToInt32(Border.Value) : null;
        set => Border = value.HasValue ? Convert.ToBoolean(value.Value) : null;
    }

    public override string Type => "rich_text_quote";
}