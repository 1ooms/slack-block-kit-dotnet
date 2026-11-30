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
    /// Throws if more than <paramref name="maxCount"/> blocks, including blocks nested in containers and layouts, are
    /// of type <typeparamref name="TBlock"/>.
    /// </summary>
    public static void ThrowIfExceedsCountOf<TBlock>(
        IEnumerable<Block> blocks,
        int maxCount,
        string blockName,
        string propertyName) where TBlock : Block
    {
        if (AllBlocks(blocks).OfType<TBlock>().Count() > maxCount)
            throw new ArgumentException($"{propertyName} cannot contain more than {maxCount} {blockName} blocks.",
                propertyName);
    }

    /// <summary>
    /// Throws if a block nested in a container or layout, or in a layout's fallback, isn't allowed on the surface,
    /// i.e. doesn't implement <typeparamref name="TSurfaceBlock"/>.
    /// </summary>
    public static void ThrowIfChildBlocksNotAllowed<TSurfaceBlock>(
        IEnumerable<Block> blocks,
        string surfaceName,
        string propertyName)
    {
        foreach (var (parent, child) in NestedBlocks(blocks))
        {
            if (child is not TSurfaceBlock)
                throw new ArgumentException(
                    $"{propertyName} cannot contain a {child.Type} block inside a {parent.Type} block, because {surfaceName} don't support {child.Type} blocks.",
                    propertyName);
        }
    }

    /// <summary>
    /// Returns whether the blocks, including blocks nested in containers and layouts, contain a
    /// <typeparamref name="TBlock"/>.
    /// </summary>
    public static bool ContainsBlock<TBlock>(IEnumerable<Block> blocks) where TBlock : Block
    {
        return AllBlocks(blocks).OfType<TBlock>().Any();
    }

    /// <summary>
    /// Throws if more than one element in the blocks, including blocks nested in containers and layouts, sets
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
    /// Throws if the cells of all <see cref="TableBlock"/>s, including tables nested in containers and layouts, contain more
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

    /// <summary>
    /// Returns the blocks and every block nested in a container or layout, depth first. A layout's fallback isn't
    /// included, because clients show it instead of the layout.
    /// </summary>
    private static IEnumerable<Block> AllBlocks(IEnumerable<Block> blocks)
    {
        foreach (var block in blocks)
        {
            yield return block;

            foreach (var child in AllBlocks(ChildBlocks(block)))
                yield return child;
        }
    }

    /// <summary>
    /// Returns every block nested in a container or layout, or in a layout's fallback, with the block that holds it,
    /// depth first.
    /// </summary>
    private static IEnumerable<(Block Parent, Block Child)> NestedBlocks(IEnumerable<Block> blocks)
    {
        foreach (var block in blocks)
        {
            var children = ChildBlocks(block);
            if (block is LayoutBlock { Fallback: { } fallback })
                children = children.Concat(fallback.Cast<Block>());

            foreach (var child in children)
            {
                yield return (block, child);

                foreach (var nested in NestedBlocks([child]))
                    yield return nested;
            }
        }
    }

    /// <summary>
    /// Returns the blocks nested directly inside a block. Only container and layout blocks have any. A layout's
    /// fallback isn't included.
    /// </summary>
    private static IEnumerable<Block> ChildBlocks(Block block)
    {
        return block switch
        {
            ContainerBlock container => container.ChildBlocks.Cast<Block>(),
            LayoutBlock layout => layout.Rows.SelectMany(row => row.Items).Select(item => (Block)item.Block),
            _ => []
        };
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