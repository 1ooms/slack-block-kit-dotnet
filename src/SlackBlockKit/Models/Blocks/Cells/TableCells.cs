using SlackBlockKit.Models.Elements;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Counts the characters in table cells, for Slack's character limits on <see cref="TableBlock"/> and
/// <see cref="DataTableBlock"/>.
/// </summary>
/// <remarks>
/// Rich text cells count the text of their text and link elements; mentions, emoji and other elements count as zero,
/// so the total is a lower bound of what Slack counts.
/// </remarks>
internal static class TableCells
{
    /// <summary>Returns the number of characters across all cells of <paramref name="rows"/>.</summary>
    public static int CharacterCount<TCell>(IEnumerable<IEnumerable<TCell>> rows) where TCell : class
    {
        return rows.SelectMany(row => row).Sum(cell => CharacterCount(cell));
    }

    private static int CharacterCount(object cell) => cell switch
    {
        RawTextCell rawText => rawText.Text.Length,
        RawNumberCell rawNumber => rawNumber.Text.Length,
        RichTextBlock richText => richText.Elements.Sum(RichTextCharacterCount),
        ActionCell action => action.Element.Text.Text.Length +
                             (action.Fallback is { } fallback ? CharacterCount(fallback) : 0),
        _ => 0
    };

    private static int RichTextCharacterCount(object element) => element switch
    {
        RichTextSectionElement section => section.Elements.Sum(RichTextCharacterCount),
        RichTextListElement list => list.Elements.Sum(RichTextCharacterCount),
        RichTextQuoteElement quote => quote.Elements.Sum(RichTextCharacterCount),
        RichTextPreformattedElement preformatted => preformatted.Elements.Sum(RichTextCharacterCount),
        TextElement text => text.Text.Length,
        LinkElement link => (link.Text ?? link.Url).Length,
        _ => 0
    };
}