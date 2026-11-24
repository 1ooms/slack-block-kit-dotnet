using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit.Models.Elements.SelectMenu;

/// <summary>
/// Represents a select menu element with an external data source dynamically loaded via typeahead.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/select-menu-element#external_select">Slack External Select Menu Documentation</seealso>
public record ExternalSelect : SelectMenuBase
{
    public ExternalSelect(
        string? actionId = null,
        PlainTextOptionObject? initialOption = null,
        int? minQueryLength = null,
        ConfirmationDialogObject? confirm = null,
        bool? focusOnLoad = null,
        PlainTextObject? placeholder = null)
        : base(actionId, placeholder, confirm, focusOnLoad)
    {
        InitialOption = initialOption;
        MinQueryLength = minQueryLength;
    }

    public override string Type => "external_select";

    [JsonPropertyName("initial_option")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PlainTextOptionObject? InitialOption { get; init; }

    public ExternalSelect WithInitialOption(PlainTextOptionObject? initialOption)
    {
        return this with { InitialOption = initialOption };
    }

    public ExternalSelect WithInitialOption(string text, string value, string? description = null)
    {
        return WithInitialOption(new PlainTextOptionObject(text, value, description));
    }

    [JsonPropertyName("min_query_length")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MinQueryLength
    {
        get;
        init => field = ThrowIfNegative(value);
    }

    public ExternalSelect WithMinQueryLength(int? minQueryLength) => this with { MinQueryLength = minQueryLength };
}