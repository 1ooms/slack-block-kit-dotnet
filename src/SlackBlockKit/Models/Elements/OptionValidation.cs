using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Provides shared validation logic and constraints for elements that offer a list of options.
/// </summary>
internal static class OptionValidation
{
    public const int MaxOptions = 100;

    /// <summary>
    /// Validates that either options or optionGroups is provided, but not both.
    /// </summary>
    public static void ValidateOptionsAndOptionGroups(
        IEnumerable<OptionObject>? options,
        IReadOnlyList<OptionGroupObject>? optionGroups,
        string? targetName = null)
    {
        var target = targetName != null ? $" for {targetName}" : string.Empty;

        if (options == null && optionGroups == null)
            throw new ArgumentException($"Either options or optionGroups must be provided{target}.");

        if (options != null && optionGroups != null)
            throw new ArgumentException($"Provide either options or optionGroups, but not both{target}.");
    }

    /// <summary>
    /// Validates that initialOption matches an option in either options or optionGroups.
    /// </summary>
    public static void ValidateInitialOption(
        IEnumerable<OptionObject>? options,
        IReadOnlyList<OptionGroupObject>? optionGroups,
        OptionObject? initialOption)
    {
        if (initialOption == null)
            return;

        if (!ContainsOption(options, optionGroups, initialOption))
        {
            throw new ArgumentException(
                "InitialOption must match one of the options in either Options or OptionGroups.Options.",
                nameof(initialOption));
        }
    }

    /// <summary>
    /// Validates that all items in initialOptions match an option in either options or optionGroups.
    /// </summary>
    public static void ValidateInitialOptions(
        IEnumerable<OptionObject>? options,
        IReadOnlyList<OptionGroupObject>? optionGroups,
        IEnumerable<OptionObject>? initialOptions)
    {
        if (initialOptions == null)
            return;

        foreach (var initialOption in initialOptions)
        {
            if (!ContainsOption(options, optionGroups, initialOption))
            {
                throw new ArgumentException(
                    "All OptionObjects within InitialOptions must match an OptionObject in Options or OptionGroups.Options.",
                    nameof(initialOptions));
            }
        }
    }

    /// <summary>
    /// Determines whether the given options or optionGroups contain a matching option.
    /// </summary>
    public static bool ContainsOption(
        IEnumerable<OptionObject>? options,
        IReadOnlyList<OptionGroupObject>? optionGroups,
        OptionObject optionToFind)
    {
        if (options != null)
            return options.Any(option => OptionMatches(option, optionToFind));

        if (optionGroups != null)
            return optionGroups.Any(group => group.Options.Any(option => OptionMatches(option, optionToFind)));

        return false;
    }

    /// <summary>
    /// Determines whether two options match exactly, as Slack requires for initial options:
    /// same instance, or equal value, text (including its type) and description.
    /// </summary>
    public static bool OptionMatches(OptionObject option, OptionObject targetOption)
    {
        if (ReferenceEquals(option, targetOption))
            return true;

        return option.Value == targetOption.Value
               && TextMatches(option.OptionText, targetOption.OptionText)
               && TextMatches(option.OptionDescription, targetOption.OptionDescription);
    }

    private static bool TextMatches(TextObject? text, TextObject? targetText)
    {
        if (text == null || targetText == null)
            return text == null && targetText == null;

        return text.Type == targetText.Type && text.Text == targetText.Text;
    }

    /// <summary>Returns the first option whose value is <paramref name="value"/>.</summary>
    /// <exception cref="InvalidOperationException">Thrown when no option has that value.</exception>
    public static T Find<T>(IEnumerable<T>? options, string value) where T : OptionObject
    {
        return options?.FirstOrDefault(option => option.Value == value)
               ?? throw new InvalidOperationException(
                   $"No option has the value '{value}'. Add the options before selecting one by value.");
    }

    /// <summary>
    /// Returns the options matching <paramref name="values"/>, in the order given and without duplicates, or
    /// <c>null</c> when <paramref name="values"/> is empty.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when a value matches no option.</exception>
    public static IReadOnlyList<T>? FindAll<T>(IEnumerable<T>? options, IReadOnlyCollection<string> values)
        where T : OptionObject
    {
        var list = options?.ToList();
        return values.Count == 0 ? null : values.Distinct().Select(value => Find(list, value)).ToList();
    }

    /// <summary>Returns <paramref name="options"/> followed by the options of every group in <paramref name="optionGroups"/>.</summary>
    public static IEnumerable<PlainTextOptionObject> All(IEnumerable<PlainTextOptionObject>? options,
        IEnumerable<OptionGroupObject>? optionGroups)
    {
        return (options ?? []).Concat(optionGroups?.SelectMany(group => group.Options) ?? []);
    }
}