namespace SlackBlockKit.Tests;

public class BlockExtensionsTests
{
    [Fact]
    public void WithBlockId_ReturnsCopyOfConcreteType()
    {
        var original = new DividerBlock();

        DividerBlock changed = original.WithBlockId("d1");

        Assert.Null(original.BlockId);
        Assert.Equal("d1", changed.BlockId);
    }

    [Fact]
    public void WithBlockId_ThrowsWhenLongerThan255Characters()
    {
        Assert.Throws<ArgumentException>(() => new DividerBlock().WithBlockId(Chars(256)));
    }
}
