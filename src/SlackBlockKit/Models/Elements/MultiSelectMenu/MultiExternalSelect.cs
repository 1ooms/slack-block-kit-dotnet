using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit.Models.Elements.MultiSelectMenu;

/// <summary>
/// Represents a multi-select menu element with an external data source dynamically loaded via typeahead.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/multi-select-menu-element#external_multi_select">Slack Multi-Select Menu External Data Source Documentation</seealso>
public record MultiExternalSelect : MultiSelectMenuBase
{
    public MultiExternalSelect(
        string? actionId = null,
        int? minQueryLength = null,
        IReadOnlyList<PlainTextOptionObject>? initialOptions = null,
        ConfirmationDialogObject? confirm = null,
        int? maxSelectedItems = null,
        PlainTextObject? placeholder = null)
        : base(actionId, placeholder, confirm, maxSelectedItems)
    {
        MinQueryLength = minQueryLength;
        InitialOptions = initialOptions;
    }

    public override string Type => "multi_external_select";

    [JsonPropertyName("initial_options")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<PlainTextOptionObject>? InitialOptions
    {
        get;
        init
        {
            value = Freeze(value);
            ValidateInitialSelectionCount(value?.Count, MaxSelectedItems);
            field = value;
        }
    }

    public MultiExternalSelect WithInitialOptions(IEnumerable<PlainTextOptionObject?>? initialOptions)
    {
        return this with { InitialOptions = initialOptions.WhereNotNull() };
    }

    public MultiExternalSelect WithInitialOptions(params PlainTextOptionObject?[]? initialOptions)
    {
        return WithInitialOptions((IEnumerable<PlainTextOptionObject?>?)initialOptions);
    }

    protected override int? InitialSelectionCount => InitialOptions?.Count;

    [JsonPropertyName("min_query_length")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MinQueryLength
    {
        get;
        init => field = ThrowIfNegative(value);
    }

    public MultiExternalSelect WithMinQueryLength(int? minQueryLength) => this with { MinQueryLength = minQueryLength };
}