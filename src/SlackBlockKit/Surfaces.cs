using SlackBlockKit.Models.Blocks;
using SlackBlockKit.Models.Surfaces;

namespace SlackBlockKit;

/// <summary>
/// Creates Slack surfaces, e.g. <c>Surfaces.Message(Blocks.Header("Hello"))</c>.
/// </summary>
/// <remarks>
/// <c>null</c> blocks are skipped, so a block can be added conditionally, e.g.
/// <c>Message(Header("Status"), hasAlert ? Alert("Degraded") : null)</c>.
/// </remarks>
/// <seealso href="https://docs.slack.dev/surfaces">Slack Surfaces Documentation</seealso>
public static class Surfaces
{
    public static HomeSurface Home(params IHomeBlock?[] blocks)
    {
        return new HomeSurface(blocks.WhereNotNull());
    }

    public static MessageSurface Message(params IMessageBlock?[] blocks)
    {
        return new MessageSurface(blocks: NullIfEmpty(blocks.WhereNotNull()));
    }

    public static MessageSurface Message(string text, params IMessageBlock?[] blocks)
    {
        return new MessageSurface(text, NullIfEmpty(blocks.WhereNotNull()));
    }

    public static ModalSurface Modal(string title, params IModalBlock?[] blocks)
    {
        return new ModalSurface(title, blocks.WhereNotNull());
    }

    /// <summary>
    /// Creates a modal with a submit button, which Slack requires when the modal contains an input block.
    /// </summary>
    public static ModalSurface Modal(string title, string submit, params IModalBlock?[] blocks)
    {
        return new ModalSurface(title, blocks.WhereNotNull(), submit);
    }

    private static IReadOnlyList<T>? NullIfEmpty<T>(IReadOnlyList<T> items) => items.Count == 0 ? null : items;
}