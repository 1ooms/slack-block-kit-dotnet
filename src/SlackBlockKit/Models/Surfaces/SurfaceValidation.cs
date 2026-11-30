using SlackBlockKit.Models.Blocks;
using SlackBlockKit.Models.Elements;

namespace SlackBlockKit.Models.Surfaces;

/// <summary>
/// Validation rules that span all blocks of a surface.
/// </summary>
internal static class SurfaceValidation
{
    /// <summary>
    /// Throws if two top-level blocks share the same non-null <see cref="Block.BlockId"/>.
    /// </summary>
    public static void ThrowIfDuplicateBlockIds(IEnumerable<Block> blocks, string propertyName)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var block in blocks)
        {
            if (block.BlockId is { } blockId && !seen.Add(blockId))
                throw new ArgumentException(
                    $"{propertyName} cannot contain more than one block with block_id '{blockId}'.",
                    propertyName);
        }
    }

    /// <summary>
    /// Throws if more than <paramref name="maxCount"/> top-level blocks are of type <typeparamref name="TBlock"/>.
    /// </summary>
    public static void ThrowIfExceedsCountOf<TBlock>(
        IEnumerable<Block> blocks,
        int maxCount,
        string blockName,
        string propertyName) where TBlock : Block
    {
        if (blocks.OfType<TBlock>().Count() > maxCount)
            throw new ArgumentException($"{propertyName} cannot contain more than {maxCount} {blockName} blocks.",
                propertyName);
    }

    /// <summary>
    /// Throws if a container's child block isn't allowed on the surface, i.e. doesn't implement
    /// <typeparamref name="TSurfaceBlock"/>.
    /// </summary>
    public static void ThrowIfChildBlocksNotAllowed<TSurfaceBlock>(
        IEnumerable<Block> blocks,
        string surfaceName,
        string propertyName)
    {
        foreach (var child in blocks.SelectMany(ChildBlocks))
        {
            if (child is not TSurfaceBlock)
                throw new ArgumentException(
                    $"{propertyName} cannot contain a {child.Type} block inside a container, because {surfaceName} don't support {child.Type} blocks.",
                    propertyName);
        }
    }

    /// <summary>
    /// Throws if more than one element in the blocks, including blocks nested in containers, sets
    /// <c>focus_on_load</c> to <c>true</c>.
    /// </summary>
    public static void ThrowIfMultipleFocusOnLoad(IEnumerable<Block> blocks, string propertyName)
    {
        var focused = AllBlocks(blocks)
            .SelectMany(Elements)
            .OfType<IFocusableElement>()
            .Count(element => element.FocusOnLoad == true);

        if (focused > 1)
            throw new ArgumentException(
                $"{propertyName} cannot contain more than one element with focus_on_load set to true.",
                propertyName);
    }

    /// <summary>
    /// Throws if the cells of all <see cref="TableBlock"/>s, including tables nested in containers, contain more
    /// than <paramref name="maxCharacters"/> characters together.
    /// </summary>
    public static void ThrowIfTableCellsExceedLength(IEnumerable<Block> blocks, int maxCharacters, string propertyName)
    {
        var length = AllBlocks(blocks).OfType<TableBlock>().Sum(table => TableCells.CharacterCount(table.Rows));

        ThrowIfLengthExceeds(length, maxCharacters, "table", propertyName);
    }

    /// <summary>
    /// Throws if the cells of all <see cref="DataTableBlock"/>s contain more than <paramref name="maxCharacters"/>
    /// characters together.
    /// </summary>
    public static void ThrowIfDataTableCellsExceedLength(IEnumerable<Block> blocks, int maxCharacters,
        string propertyName)
    {
        var length = AllBlocks(blocks).OfType<DataTableBlock>().Sum(table => TableCells.CharacterCount(table.Rows));

        ThrowIfLengthExceeds(length, maxCharacters, "data table", propertyName);
    }

    /// <summary>
    /// Throws if the text of all <see cref="MarkdownBlock"/>s contains more than <paramref name="maxCharacters"/>
    /// characters together.
    /// </summary>
    public static void ThrowIfMarkdownExceedsLength(IEnumerable<Block> blocks, int maxCharacters, string propertyName)
    {
        var length = AllBlocks(blocks).OfType<MarkdownBlock>().Sum(markdown => markdown.Text.Length);

        ThrowIfLengthExceeds(length, maxCharacters, "markdown", propertyName);
    }

    private static void ThrowIfLengthExceeds(int length, int maxCharacters, string blockName, string propertyName)
    {
        if (length > maxCharacters)
            throw new ArgumentException(
                $"{propertyName} cannot contain more than {maxCharacters} characters across all {blockName} blocks, but contains {length}.",
                propertyName);
    }

    /// <summary>Returns the blocks and every block nested in a container, depth first.</summary>
    private static IEnumerable<Block> AllBlocks(IEnumerable<Block> blocks)
    {
        foreach (var block in blocks)
        {
            yield return block;

            foreach (var child in AllBlocks(ChildBlocks(block)))
                yield return child;
        }
    }

    /// <summary>Returns the blocks nested directly inside a block. Only container blocks have any.</summary>
    private static IEnumerable<Block> ChildBlocks(Block block)
    {
        if (block is ContainerBlock container)
            return container.ChildBlocks.Cast<Block>();

        return [];
    }

    /// <summary>Returns the interactive elements a block holds directly.</summary>
    private static IEnumerable<object> Elements(Block block)
    {
        return block switch
        {
            ActionsBlock actions => actions.Elements,
            InputBlock input => [input.Element],
            SectionBlock section when section.Accessory != null => [section.Accessory],
            _ => []
        };
    }
}