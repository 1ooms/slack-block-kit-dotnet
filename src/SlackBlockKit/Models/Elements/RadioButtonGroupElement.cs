using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a radio button group element that allows users to choose one item from a list of possible options.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/radio-button-group-element">Slack Radio Button Group Element Documentation</seealso>
public record RadioButtonGroupElement : ActionElement, IActionsElement, IInputElement, ISectionElement
{
    private const int MaxOptions = 10;

    public RadioButtonGroupElement(
        IReadOnlyList<TextOptionObject> options,
        string? actionId = null,
        TextOptionObject? initialOption = null,
        ConfirmationDialogObject? confirm = null,
        bool? focusOnLoad = null)
    {
        Options = options;
        ActionId = actionId;
        InitialOption = initialOption;
        Confirm = confirm;
        FocusOnLoad = focusOnLoad;
    }

    public override string Type => "radio_buttons";

    [JsonPropertyName("options")]
    public IReadOnlyList<TextOptionObject> Options
    {
        get;
        init
        {
            value = Freeze(value);
            ThrowIfNullOrEmptyOrExceedsCount(value, MaxOptions);
            ValidateInitialOption(value, InitialOption);
            field = value;
        }
    }

    [JsonPropertyName("initial_option")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TextOptionObject? InitialOption
    {
        get;
        init
        {
            ValidateInitialOption(Options, value);
            field = value;
        }
    }

    [JsonPropertyName("confirm")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ConfirmationDialogObject? Confirm { get; init; }

    [JsonPropertyName("focus_on_load")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FocusOnLoad { get; init; }

    private static void ValidateInitialOption(IReadOnlyList<TextOptionObject> options, TextOptionObject? initialOption)
    {
        if (initialOption != null && !options.Any(option => OptionValidation.OptionMatches(option, initialOption)))
            throw new ArgumentException("InitialOption must be present in Options.", nameof(InitialOption));
    }
}