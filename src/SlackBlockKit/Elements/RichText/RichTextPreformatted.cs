using System.Text.Json.Serialization;

namespace SlackBlockKit.Elements.RichText;

/// <summary>
/// Represents a rich text preformatted code element.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/rich-text-preformatted-element">Slack Rich Text Preformatted Element Documentation</seealso>
public class RichTextPreformattedElement : RichTextElement
{
    [JsonConstructor]
    public RichTextPreformattedElement(
        List<IRichTextPreformattedSubElement> elements,
        bool? border = null,
        string? language = null)
    {
        Elements = elements;
        Border = border;
        Language = language;
    }

    public RichTextPreformattedElement(params IRichTextPreformattedSubElement[] elements)
        : this(elements.ToList())
    {
    }

    [JsonPropertyName("elements")]
    public List<IRichTextPreformattedSubElement> Elements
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

    [JsonPropertyName("language")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Language { get; set; }

    public override string Type => "rich_text_preformatted";
}