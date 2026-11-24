using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Elements.RichText;

/// <summary>
/// Represents a rich text preformatted code element.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/rich-text-preformatted-element">Slack Rich Text Preformatted Element Documentation</seealso>
public record RichTextPreformattedElement : RichTextElement
{
    [JsonConstructor]
    public RichTextPreformattedElement(
        IReadOnlyList<IRichTextPreformattedSubElement> elements,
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
    public IReadOnlyList<IRichTextPreformattedSubElement> Elements
    {
        get;
        init => field = ThrowIfNull(Freeze(value));
    }

    [JsonIgnore] public bool? Border { get; init; }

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

    [JsonPropertyName("language")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Language { get; init; }

    public override string Type => "rich_text_preformatted";
}