using System.Diagnostics.CodeAnalysis;

namespace SlackBlockKit;

/// <summary>
/// Helpers for the <c>params</c> collections of the factory and fluent methods.
/// </summary>
internal static class EnumerableExtensions
{
    /// <summary>
    /// Returns <paramref name="items"/> as a list without its <c>null</c> items, so callers can write inline
    /// conditionals such as <c>Message(Header("Status"), hasAlert ? Alert("Degraded") : null)</c>.
    /// </summary>
    /// <returns>The non-null items, or <c>null</c> when <paramref name="items"/> is <c>null</c>.</returns>
    [return: NotNullIfNotNull(nameof(items))]
    public static IReadOnlyList<T>? WhereNotNull<T>(this IEnumerable<T?>? items) where T : class
    {
        return items?.Where(item => item is not null).Cast<T>().ToList().AsReadOnly();
    }
}
