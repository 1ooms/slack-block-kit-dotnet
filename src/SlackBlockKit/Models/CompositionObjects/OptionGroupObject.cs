using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit.Models.CompositionObjects;

/// <summary>
/// Provides a way to group options in a select menu or multi-select menu.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/composition-objects/option-group-object">Slack Option Group Documentation</seealso>
public record OptionGroupObject : CompositionObject
{
    private const int MaxLabelLength = 75;
    private const int MaxOptions = 100;

    [JsonConstructor]
    public OptionGroupObject(PlainTextObject label, IReadOnlyList<PlainTextOptionObject> options)
    {
        Label = label;
        Options = options;
    }

    public OptionGroupObject(string label, IReadOnlyList<PlainTextOptionObject> options)
        : this(new PlainTextObject(label), options)
    {
    }

    [JsonPropertyName("label")]
    public PlainTextObject Label
    {
        get;
        init => field = ThrowIfNullOrExceedsLength(value, MaxLabelLength);
    }

    public OptionGroupObject WithLabel(PlainTextObject label) => this with { Label = label };

    [JsonPropertyName("options")]
    public IReadOnlyList<PlainTextOptionObject> Options
    {
        get;
        init => field = ThrowIfNullOrEmptyOrExceedsCount(Freeze(value), MaxOptions);
    }

    public OptionGroupObject WithOptions(IEnumerable<PlainTextOptionObject?> options)
    {
        return this with { Options = options.WhereNotNull() };
    }

    public OptionGroupObject WithOptions(params PlainTextOptionObject?[] options)
    {
        return WithOptions((IEnumerable<PlainTextOptionObject?>)options);
    }
}