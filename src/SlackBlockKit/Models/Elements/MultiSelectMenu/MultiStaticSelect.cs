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

    public MultiStaticSelect WithOptions(IEnumerable<PlainTextOptionObject?>? options)
    {
        return this with { Options = options.WhereNotNull() };
    }

    public MultiStaticSelect WithOptions(params PlainTextOptionObject?[]? options)
    {
        return WithOptions((IEnumerable<PlainTextOptionObject?>?)options);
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

    public MultiStaticSelect WithOptionGroups(IEnumerable<OptionGroupObject?>? optionGroups)
    {
        return this with { OptionGroups = optionGroups.WhereNotNull() };
    }

    public MultiStaticSelect WithOptionGroups(params OptionGroupObject?[]? optionGroups)
    {
        return WithOptionGroups((IEnumerable<OptionGroupObject?>?)optionGroups);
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

    public MultiStaticSelect WithInitialOptions(IEnumerable<PlainTextOptionObject?>? initialOptions)
    {
        return this with { InitialOptions = initialOptions.WhereNotNull() };
    }

    public MultiStaticSelect WithInitialOptions(params PlainTextOptionObject?[]? initialOptions)
    {
        return WithInitialOptions((IEnumerable<PlainTextOptionObject?>?)initialOptions);
    }

    /// <summary>
    /// Returns a copy with the options whose values are <paramref name="values"/> selected initially, searched in
    /// <see cref="Options"/> and <see cref="OptionGroups"/>. Add the options first.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when a value matches none of the options.</exception>
    public MultiStaticSelect WithInitialOptions(params string[] values)
    {
        return WithInitialOptions(OptionValidation.FindAll(OptionValidation.All(Options, OptionGroups), values));
    }

    protected override int? InitialSelectionCount => InitialOptions?.Count;

    [JsonPropertyName("focus_on_load")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FocusOnLoad { get; init; }

    public MultiStaticSelect WithFocusOnLoad(bool? focusOnLoad = true) => this with { FocusOnLoad = focusOnLoad };
}