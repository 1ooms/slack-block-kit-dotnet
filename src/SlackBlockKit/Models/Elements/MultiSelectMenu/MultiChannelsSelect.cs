using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit.Models.Elements.MultiSelectMenu;

/// <summary>
/// Represents a multi-select menu element that allows selecting multiple public channels in the workspace.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/multi-select-menu-element#channel_multi_select">Slack Multi-Select Menu Channels Documentation</seealso>
public record MultiChannelsSelect : MultiSelectMenuBase
{
    public MultiChannelsSelect(
        string? actionId = null,
        IReadOnlyList<string>? initialChannels = null,
        ConfirmationDialogObject? confirm = null,
        int? maxSelectedItems = null,
        bool? focusOnLoad = null,
        PlainTextObject? placeholder = null)
        : base(actionId, placeholder, confirm, maxSelectedItems)
    {
        InitialChannels = initialChannels;
        FocusOnLoad = focusOnLoad;
    }

    public override string Type => "multi_channels_select";

    [JsonPropertyName("initial_channels")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? InitialChannels
    {
        get;
        init
        {
            value = Freeze(value);
            ValidateInitialSelectionCount(value?.Count, MaxSelectedItems);
            field = value;
        }
    }

    public MultiChannelsSelect WithInitialChannels(IEnumerable<string?>? initialChannels)
    {
        return this with { InitialChannels = initialChannels.WhereNotNull() };
    }

    public MultiChannelsSelect WithInitialChannels(params string?[]? initialChannels)
    {
        return WithInitialChannels((IEnumerable<string?>?)initialChannels);
    }

    protected override int? InitialSelectionCount => InitialChannels?.Count;

    [JsonPropertyName("focus_on_load")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FocusOnLoad { get; init; }

    public MultiChannelsSelect WithFocusOnLoad(bool? focusOnLoad = true) => this with { FocusOnLoad = focusOnLoad };
}