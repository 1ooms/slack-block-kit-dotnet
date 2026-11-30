global using static SlackBlockKit.Validation;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.Elements;

namespace SlackBlockKit;

/// <summary>
/// Provides shared validation helpers for Slack Block Kit components.
/// </summary>
internal static class Validation
{
    /// <summary>
    /// Throws an <see cref="ArgumentNullException"/> if <paramref name="value"/> is <c>null</c>.
    /// </summary>
    /// <typeparam name="T">The type of the value to check.</typeparam>
    /// <param name="value">The value to check.</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated non-null value.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <c>null</c>.</exception>
    public static T ThrowIfNull<T>(
        [NotNull] T? value,
        [CallerMemberName] string? propertyName = null)
    {
        ArgumentNullException.ThrowIfNull(value, propertyName);
        return value;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException"/> if <paramref name="value"/> is an empty string.
    /// Does not throw if <paramref name="value"/> is <c>null</c>.
    /// </summary>
    /// <param name="value">The string value to check.</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated string.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="value"/> is an empty string.</exception>
    public static string? ThrowIfEmpty(string? value, [CallerMemberName] string? propertyName = null)
    {
        if (value is { Length: 0 })
            throw new ArgumentException($"{propertyName} cannot be an empty string.", propertyName);

        return value;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentNullException"/> if <paramref name="value"/> is <c>null</c>,
    /// or an <see cref="ArgumentException"/> if <paramref name="value"/> is an empty string.
    /// </summary>
    /// <param name="value">The string value to check.</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated non-null string.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="value"/> is an empty string.</exception>
    public static string ThrowIfNullOrEmpty([NotNull] string? value, [CallerMemberName] string? propertyName = null)
    {
        ArgumentException.ThrowIfNullOrEmpty(value, propertyName);
        return value;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException"/> if <paramref name="value"/> exceeds <paramref name="maxLength"/> characters.
    /// Does not throw if <paramref name="value"/> is <c>null</c>.
    /// </summary>
    /// <param name="value">The string value to check.</param>
    /// <param name="maxLength">The maximum allowed character length.</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated string.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="value"/> exceeds <paramref name="maxLength"/> characters.</exception>
    public static string? ThrowIfExceedsLength(string? value, int maxLength,
        [CallerMemberName] string? propertyName = null)
    {
        if (value != null && value.Length > maxLength)
            throw new ArgumentException($"{propertyName} cannot exceed {maxLength} characters.", propertyName);

        return value;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException"/> if <paramref name="value"/> is not <c>null</c>
    /// and its <see cref="TextObject.Text"/> exceeds <paramref name="maxLength"/> characters.
    /// Does not throw if <paramref name="value"/> is <c>null</c>.
    /// </summary>
    /// <typeparam name="TText">The text object type.</typeparam>
    /// <param name="value">The text object to check.</param>
    /// <param name="maxLength">The maximum allowed character length of the inner text.</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated text object.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="value"/>'s text exceeds <paramref name="maxLength"/> characters.</exception>
    public static TText? ThrowIfExceedsLength<TText>(
        TText? value,
        int maxLength,
        [CallerMemberName] string? propertyName = null)
        where TText : TextObject
    {
        if (value != null)
            ThrowIfExceedsLength(value.Text, maxLength, propertyName);

        return value;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException"/> if <paramref name="value"/> is an empty string
    /// or exceeds <paramref name="maxLength"/> characters.
    /// Does not throw if <paramref name="value"/> is <c>null</c>.
    /// </summary>
    /// <param name="value">The string value to check.</param>
    /// <param name="maxLength">The maximum allowed character length.</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated string.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="value"/> is an empty string or exceeds <paramref name="maxLength"/> characters.</exception>
    public static string? ThrowIfEmptyOrExceedsLength(string? value, int maxLength,
        [CallerMemberName] string? propertyName = null)
    {
        ThrowIfEmpty(value, propertyName);
        ThrowIfExceedsLength(value, maxLength, propertyName);
        return value;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentNullException"/> if <paramref name="value"/> is <c>null</c>,
    /// or an <see cref="ArgumentException"/> if <paramref name="value"/> is an empty string
    /// or exceeds <paramref name="maxLength"/> characters.
    /// </summary>
    /// <param name="value">The string value to check.</param>
    /// <param name="maxLength">The maximum allowed character length.</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated non-null string.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="value"/> is an empty string or exceeds <paramref name="maxLength"/> characters.</exception>
    public static string ThrowIfNullOrEmptyOrExceedsLength([NotNull] string? value, int maxLength,
        [CallerMemberName] string? propertyName = null)
    {
        ThrowIfNullOrEmpty(value, propertyName);
        ThrowIfExceedsLength(value, maxLength, propertyName);
        return value;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentNullException"/> if <paramref name="value"/> is <c>null</c>,
    /// or an <see cref="ArgumentException"/> if <paramref name="value"/> exceeds <paramref name="maxLength"/> characters.
    /// </summary>
    /// <param name="value">The string value to check.</param>
    /// <param name="maxLength">The maximum allowed character length.</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated non-null string.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="value"/> exceeds <paramref name="maxLength"/> characters.</exception>
    public static string ThrowIfNullOrExceedsLength([NotNull] string? value, int maxLength,
        [CallerMemberName] string? propertyName = null)
    {
        ThrowIfNull(value, propertyName);
        ThrowIfExceedsLength(value, maxLength, propertyName);
        return value;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentNullException"/> if <paramref name="value"/> is <c>null</c>,
    /// or an <see cref="ArgumentException"/> if its <see cref="TextObject.Text"/> exceeds <paramref name="maxLength"/> characters.
    /// </summary>
    /// <typeparam name="TText">The text object type.</typeparam>
    /// <param name="value">The text object to check.</param>
    /// <param name="maxLength">The maximum allowed character length of the inner text.</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated non-null text object.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="value"/>'s text exceeds <paramref name="maxLength"/> characters.</exception>
    public static TText ThrowIfNullOrExceedsLength<TText>(
        [NotNull] TText? value,
        int maxLength,
        [CallerMemberName] string? propertyName = null)
        where TText : TextObject
    {
        ThrowIfNull(value, propertyName);
        ThrowIfExceedsLength(value.Text, maxLength, propertyName);
        return value;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException"/> if <paramref name="collection"/> is not <c>null</c> but contains 0 items.
    /// Does not throw if <paramref name="collection"/> is <c>null</c>.
    /// </summary>
    /// <typeparam name="T">The type of the items in the collection.</typeparam>
    /// <param name="collection">The collection to validate.</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated collection.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="collection"/> contains 0 items.</exception>
    public static IReadOnlyList<T>? ThrowIfEmpty<T>(
        IReadOnlyList<T>? collection,
        [CallerMemberName] string? propertyName = null)
    {
        if (collection != null && collection.Count == 0)
            throw new ArgumentException($"{propertyName} cannot be empty.", propertyName);

        return collection;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentNullException"/> if <paramref name="collection"/> is <c>null</c>,
    /// or an <see cref="ArgumentException"/> if <paramref name="collection"/> contains 0 items.
    /// </summary>
    /// <typeparam name="T">The type of the items in the collection.</typeparam>
    /// <param name="collection">The collection to validate.</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated non-null collection.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="collection"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="collection"/> contains 0 items.</exception>
    public static IReadOnlyList<T> ThrowIfNullOrEmpty<T>(
        [NotNull] IReadOnlyList<T>? collection,
        [CallerMemberName] string? propertyName = null)
    {
        ArgumentNullException.ThrowIfNull(collection, propertyName);

        if (collection.Count == 0)
            throw new ArgumentException($"{propertyName} cannot be empty.", propertyName);

        return collection;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException"/> if <paramref name="collection"/> contains more than <paramref name="maxCount"/> items.
    /// Does not throw if <paramref name="collection"/> is <c>null</c>.
    /// </summary>
    /// <typeparam name="T">The type of the items in the collection.</typeparam>
    /// <param name="collection">The collection to validate.</param>
    /// <param name="maxCount">The maximum allowed number of items.</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated collection.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="collection"/> contains more than <paramref name="maxCount"/> items.</exception>
    public static IReadOnlyList<T>? ThrowIfExceedsCount<T>(
        IReadOnlyList<T>? collection,
        int maxCount,
        [CallerMemberName] string? propertyName = null)
    {
        if (collection != null && collection.Count > maxCount)
            throw new ArgumentException($"{propertyName} cannot contain more than {maxCount} items.", propertyName);

        return collection;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException"/> if <paramref name="collection"/> is empty
    /// or contains more than <paramref name="maxCount"/> items.
    /// Does not throw if <paramref name="collection"/> is <c>null</c>.
    /// </summary>
    /// <typeparam name="T">The type of the items in the collection.</typeparam>
    /// <param name="collection">The collection to validate.</param>
    /// <param name="maxCount">The maximum allowed number of items.</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated collection.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="collection"/> is empty or contains more than <paramref name="maxCount"/> items.</exception>
    public static IReadOnlyList<T>? ThrowIfEmptyOrExceedsCount<T>(
        IReadOnlyList<T>? collection,
        int maxCount,
        [CallerMemberName] string? propertyName = null)
    {
        ThrowIfEmpty(collection, propertyName);
        ThrowIfExceedsCount(collection, maxCount, propertyName);
        return collection;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentNullException"/> if <paramref name="collection"/> is <c>null</c>,
    /// or an <see cref="ArgumentException"/> if <paramref name="collection"/> is empty
    /// or contains more than <paramref name="maxCount"/> items.
    /// </summary>
    /// <typeparam name="T">The type of the items in the collection.</typeparam>
    /// <param name="collection">The collection to validate.</param>
    /// <param name="maxCount">The maximum allowed number of items.</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated non-null collection.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="collection"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="collection"/> is empty or contains more than <paramref name="maxCount"/> items.</exception>
    public static IReadOnlyList<T> ThrowIfNullOrEmptyOrExceedsCount<T>(
        [NotNull] IReadOnlyList<T>? collection,
        int maxCount,
        [CallerMemberName] string? propertyName = null)
    {
        ThrowIfNullOrEmpty(collection, propertyName);
        ThrowIfExceedsCount(collection, maxCount, propertyName);
        return collection;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentNullException"/> if <paramref name="collection"/> is <c>null</c>,
    /// or an <see cref="ArgumentException"/> if <paramref name="collection"/> contains more than <paramref name="maxCount"/> items.
    /// </summary>
    /// <typeparam name="T">The type of the items in the collection.</typeparam>
    /// <param name="collection">The collection to validate.</param>
    /// <param name="maxCount">The maximum allowed number of items.</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated non-null collection.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="collection"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="collection"/> contains more than <paramref name="maxCount"/> items.</exception>
    public static IReadOnlyList<T> ThrowIfNullOrExceedsCount<T>(
        [NotNull] IReadOnlyList<T>? collection,
        int maxCount,
        [CallerMemberName] string? propertyName = null)
    {
        ThrowIfNull(collection, propertyName);
        ThrowIfExceedsCount(collection, maxCount, propertyName);
        return collection;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException"/> if two <see cref="ActionElement"/>s in <paramref name="elements"/>
    /// share the same non-null <see cref="ActionElement.ActionId"/>.
    /// Items that aren't action elements, and elements without an action_id, are ignored.
    /// Does not throw if <paramref name="elements"/> is <c>null</c>.
    /// </summary>
    /// <typeparam name="T">The type of the items in the collection.</typeparam>
    /// <param name="elements">The elements of a single block.</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated collection.</returns>
    /// <exception cref="ArgumentException">Thrown when two elements share an action_id.</exception>
    [return: NotNullIfNotNull(nameof(elements))]
    public static IReadOnlyList<T>? ThrowIfDuplicateActionIds<T>(
        IReadOnlyList<T>? elements,
        [CallerMemberName] string? propertyName = null)
    {
        if (elements == null)
            return null;

        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var element in elements.OfType<ActionElement>())
        {
            if (element.ActionId is { } actionId && !seen.Add(actionId))
                throw new ArgumentException(
                    $"{propertyName} cannot contain more than one element with action_id '{actionId}'.",
                    propertyName);
        }

        return elements;
    }

    /// <summary>
    /// Copies <paramref name="collection"/> into a new read-only list.
    /// Returns <c>null</c> if <paramref name="collection"/> is <c>null</c>.
    /// </summary>
    /// <remarks>
    /// Every collection property stores the result of this method instead of the collection it was given, so that
    /// the property cannot change after validation.
    /// Call it before validating, so the collection that's checked is the one that's stored.
    /// </remarks>
    /// <typeparam name="T">The type of the items in the collection.</typeparam>
    /// <param name="collection">The collection to copy.</param>
    /// <returns>A read-only copy of <paramref name="collection"/>.</returns>
    [return: NotNullIfNotNull(nameof(collection))]
    public static IReadOnlyList<T>? Freeze<T>(IEnumerable<T>? collection)
    {
        return collection == null ? null : Array.AsReadOnly(collection.ToArray());
    }

    /// <summary>
    /// Copies a list of rows, and each row in it, into new read-only lists.
    /// Returns <c>null</c> if <paramref name="rows"/> is <c>null</c>; a <c>null</c> row stays <c>null</c>.
    /// </summary>
    /// <typeparam name="T">The type of the items in each row.</typeparam>
    /// <param name="rows">The rows to copy.</param>
    /// <returns>A read-only copy of <paramref name="rows"/>, holding read-only copies of its rows.</returns>
    /// <seealso cref="Freeze{T}"/>
    [return: NotNullIfNotNull(nameof(rows))]
    public static IReadOnlyList<IReadOnlyList<T>>? FreezeRows<T>(IEnumerable<IEnumerable<T>>? rows)
    {
        return rows == null ? null : Array.AsReadOnly(rows.Select(row => Freeze(row)!).ToArray());
    }

    /// <summary>
    /// Determines whether the specified string is a valid absolute URL.
    /// </summary>
    /// <param name="value">The string value to check.</param>
    /// <returns><c>true</c> if <paramref name="value"/> is a valid URL; otherwise, <c>false</c>.</returns>
    public static bool IsValidUrl([NotNullWhen(true)] string? value)
    {
        return value != null
               && Uri.TryCreate(value, UriKind.Absolute, out var uri)
               && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
               && uri.Host.Length > 0
               && Uri.IsWellFormedUriString(value, UriKind.Absolute);
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException"/> if <paramref name="value"/> is not <c>null</c>
    /// and is not a valid absolute URL.
    /// Does not throw if <paramref name="value"/> is <c>null</c>.
    /// </summary>
    /// <param name="value">The URL string to check.</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated URL string.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="value"/> is not a valid URL.</exception>
    public static string? ThrowIfNotValidUrl(string? value, [CallerMemberName] string? propertyName = null)
    {
        if (value != null && !IsValidUrl(value))
            throw new ArgumentException($"{propertyName} must be a valid URL.", propertyName);

        return value;
    }

    /// <summary>
    /// Determines whether the specified string is a valid absolute URL with HTTPS scheme.
    /// </summary>
    /// <param name="value">The string value to check.</param>
    /// <returns><c>true</c> if <paramref name="value"/> is a valid HTTPS URL; otherwise, <c>false</c>.</returns>
    public static bool IsValidHttpsUrl([NotNullWhen(true)] string? value)
    {
        return value != null
               && Uri.TryCreate(value, UriKind.Absolute, out var uri)
               && uri.Scheme == Uri.UriSchemeHttps
               && uri.Host.Length > 0
               && Uri.IsWellFormedUriString(value, UriKind.Absolute);
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException"/> if <paramref name="value"/> is not <c>null</c>
    /// and is not a valid absolute URL with HTTPS scheme.
    /// Does not throw if <paramref name="value"/> is <c>null</c>.
    /// </summary>
    /// <param name="value">The URL string to check.</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated URL string.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="value"/> is not a valid HTTPS URL.</exception>
    public static string? ThrowIfNotValidHttpsUrl(string? value, [CallerMemberName] string? propertyName = null)
    {
        if (value != null && !IsValidHttpsUrl(value))
            throw new ArgumentException($"{propertyName} must be a valid HTTPS URL.", propertyName);

        return value;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException"/> if <paramref name="value"/> is less than <paramref name="min"/>.
    /// </summary>
    /// <param name="value">The integer value to check.</param>
    /// <param name="min">The minimum allowed value (inclusive).</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated integer.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="value"/> is less than <paramref name="min"/>.</exception>
    public static int? ThrowIfLessThan(int? value, int min, [CallerMemberName] string? propertyName = null)
    {
        if (value != null && value < min)
            throw new ArgumentException($"{propertyName} cannot be less than {min}.", propertyName);

        return value;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException"/> if <paramref name="value"/> is zero or negative.
    /// Does not throw if <paramref name="value"/> is <c>null</c>.
    /// </summary>
    /// <param name="value">The integer value to check.</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated integer.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="value"/> is zero or negative.</exception>
    public static int? ThrowIfNotPositive(int? value, [CallerMemberName] string? propertyName = null)
    {
        if (value != null && value <= 0)
            throw new ArgumentException($"{propertyName} must be greater than 0.", propertyName);

        return value;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException"/> if <paramref name="value"/> is negative or not a number.
    /// Does not throw if <paramref name="value"/> is <c>null</c> or zero.
    /// </summary>
    /// <param name="value">The number to check.</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated number.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="value"/> is negative or <see cref="double.NaN"/>.</exception>
    public static double? ThrowIfNegative(double? value, [CallerMemberName] string? propertyName = null)
    {
        // Written as "not >= 0" so NaN, which isn't zero or positive either, is rejected too.
        if (value != null && !(value >= 0))
            throw new ArgumentException($"{propertyName} cannot be negative.", propertyName);

        return value;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException"/> if <paramref name="value"/> is negative.
    /// Does not throw if <paramref name="value"/> is <c>null</c> or zero.
    /// </summary>
    /// <param name="value">The integer value to check.</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated integer.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="value"/> is negative.</exception>
    public static int? ThrowIfNegative(int? value, [CallerMemberName] string? propertyName = null)
    {
        if (value != null && value < 0)
            throw new ArgumentException($"{propertyName} cannot be negative.", propertyName);

        return value;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException"/> if <paramref name="value"/> is greater than <paramref name="max"/>.
    /// </summary>
    /// <param name="value">The integer value to check.</param>
    /// <param name="max">The maximum allowed value (inclusive).</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated integer.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="value"/> is greater than <paramref name="max"/>.</exception>
    public static int? ThrowIfGreaterThan(int? value, int max, [CallerMemberName] string? propertyName = null)
    {
        if (value != null && value > max)
            throw new ArgumentException($"{propertyName} cannot be greater than {max}.", propertyName);

        return value;
    }

    /// <summary>
    /// Throws an <see cref="ArgumentException"/> if <paramref name="value"/> is less than <paramref name="min"/>
    /// or greater than <paramref name="max"/>.
    /// </summary>
    /// <param name="value">The integer value to check.</param>
    /// <param name="min">The minimum allowed value (inclusive).</param>
    /// <param name="max">The maximum allowed value (inclusive).</param>
    /// <param name="propertyName">The name of the property being validated, automatically captured.</param>
    /// <returns>The validated integer.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="value"/> is not between <paramref name="min"/> and <paramref name="max"/>, or when <paramref name="min"/> is greater than <paramref name="max"/>.</exception>
    public static int? ThrowIfNotBetween(int? value, int min, int max, [CallerMemberName] string? propertyName = null)
    {
        if (min > max)
            throw new ArgumentException("The minimum value cannot be greater than the maximum value.", nameof(min));

        if (value != null && (value < min || value > max))
            throw new ArgumentException($"{propertyName} must be between {min} and {max}.", propertyName);

        return value;
    }
}