using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a checkboxes element that allows users to choose multiple items from a list of options.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/checkboxes-element">Slack Checkboxes Element Documentation</seealso>
public record CheckboxesElement : ActionElement, IActionsElement, IInputElement, ISectionElement
{
    private const int MaxOptions = 10;

    public CheckboxesElement(
        IReadOnlyList<TextOptionObject> options,
        string? actionId = null,
        bool? focusOnLoad = null,
        IReadOnlyList<TextOptionObject>? initialOptions = null,
        ConfirmationDialogObject? confirm = null,
        IReadOnlyList<string>? visibleToUserIds = null)
    {
        ValidateInitialOptions(options, initialOptions);

        Options = options;
        ActionId = actionId;
        FocusOnLoad = focusOnLoad;
        InitialOptions = initialOptions;
        Confirm = confirm;
        VisibleToUserIds = visibleToUserIds;
    }

    public override string Type => "checkboxes";

    [JsonPropertyName("options")]
    public IReadOnlyList<TextOptionObject> Options
    {
        get;
        init
        {
            value = Freeze(value);
            ThrowIfNullOrEmptyOrExceedsCount(value, MaxOptions);
            ValidateInitialOptions(value, InitialOptions);
            field = value;
        }
    }

    [JsonPropertyName("initial_options")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TextOptionObject>? InitialOptions
    {
        get;
        init
        {
            value = Freeze(value);
            ValidateInitialOptions(Options, value);
            field = value;
        }
    }

    [JsonPropertyName("confirm")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ConfirmationDialogObject? Confirm { get; init; }

    [JsonPropertyName("focus_on_load")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FocusOnLoad { get; init; }

    [JsonPropertyName("visible_to_user_ids")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? VisibleToUserIds
    {
        get;
        init => field = Freeze(value);
    }

    private static void ValidateInitialOptions(IReadOnlyList<TextOptionObject> options,
        IReadOnlyList<TextOptionObject>? initialOptions)
    {
        if (initialOptions == null) return;
        ThrowIfExceedsCount(initialOptions, MaxOptions);

        foreach (var initialOption in initialOptions)
            if (!options.Any(option => OptionValidation.OptionMatches(option, initialOption)))
                throw new ArgumentException("All items in InitialOptions must be present in Options.",
                    nameof(InitialOptions));
    }
}