using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit.Models.Elements.MultiSelectMenu;

/// <summary>
/// Represents a multi-select menu element with a static list of options.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/multi-select-menu-element#static_multi_select">Slack Multi-Select Menu Static Options Documentation</seealso>
public record MultiStaticSelect : MultiSelectMenuBase
{
    public MultiStaticSelect(
        string? actionId = null,
        IReadOnlyList<PlainTextOptionObject>? options = null,
        IReadOnlyList<OptionGroupObject>? optionGroups = null,
        IReadOnlyList<PlainTextOptionObject>? initialOptions = null,
        ConfirmationDialogObject? confirm = null,
        int? maxSelectedItems = null,
        bool? focusOnLoad = null,
        PlainTextObject? placeholder = null)
        : base(actionId, placeholder, confirm, maxSelectedItems)
    {
        OptionValidation.ValidateOptionsAndOptionGroups(options, optionGroups, nameof(MultiStaticSelect));

        if (options != null) Options = options;
        if (optionGroups != null) OptionGroups = optionGroups;
        if (initialOptions != null) InitialOptions = initialOptions;
        FocusOnLoad = focusOnLoad;
    }

    public override string Type => "multi_static_select";

    [JsonPropertyName("options")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<PlainTextOptionObject>? Options
    {
        get;
        init
        {
            value = Freeze(value);
            ThrowIfEmptyOrExceedsCount(value, OptionValidation.MaxOptions);
            OptionValidation.ValidateOptionsAndOptionGroups(value, OptionGroups, nameof(MultiStaticSelect));
            OptionValidation.ValidateInitialOptions(value, OptionGroups, InitialOptions);
            field = value;
        }
    }

    [JsonPropertyName("option_groups")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<OptionGroupObject>? OptionGroups
    {
        get;
        init
        {
            value = Freeze(value);
            ThrowIfEmptyOrExceedsCount(value, OptionValidation.MaxOptions);
            OptionValidation.ValidateOptionsAndOptionGroups(Options, value, nameof(MultiStaticSelect));
            OptionValidation.ValidateInitialOptions(Options, value, InitialOptions);
            field = value;
        }
    }

    [JsonPropertyName("initial_options")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<PlainTextOptionObject>? InitialOptions
    {
        get;
        init
        {
            value = Freeze(value);
            ThrowIfExceedsCount(value, OptionValidation.MaxOptions);
            OptionValidation.ValidateInitialOptions(Options, OptionGroups, value);
            ValidateInitialSelectionCount(value?.Count, MaxSelectedItems);
            field = value;
        }
    }

    protected override int? InitialSelectionCount => InitialOptions?.Count;

    [JsonPropertyName("focus_on_load")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FocusOnLoad { get; init; }
}