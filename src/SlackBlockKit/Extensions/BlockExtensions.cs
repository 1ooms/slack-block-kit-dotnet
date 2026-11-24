using SlackBlockKit.Models.Blocks;

namespace SlackBlockKit;

/// <summary>
/// Fluent methods for properties declared on <see cref="Block"/>, returning the concrete block type.
/// </summary>
public static class BlockExtensions
{
    public static T WithBlockId<T>(this T block, string? blockId) where T : Block
    {
        // `with` on the base type clones the runtime type, so the cast back to T is safe.
        return (T)((Block)block with { BlockId = blockId });
    }
}
