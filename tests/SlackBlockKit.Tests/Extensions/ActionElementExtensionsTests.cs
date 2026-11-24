namespace SlackBlockKit.Tests;

public class ActionElementExtensionsTests
{
    [Fact]
    public void WithActionId_ReturnsCopyOfConcreteType()
    {
        var original = new ButtonElement("Click", "old", "value");

        ButtonElement changed = original.WithActionId("new");

        Assert.Equal("old", original.ActionId);
        Assert.Equal("new", changed.ActionId);
        Assert.Equal("value", changed.Value);
    }

    [Fact]
    public void WithActionId_ThrowsWhenLongerThan255Characters()
    {
        Assert.Throws<ArgumentException>(() => new ButtonElement("Click").WithActionId(Chars(256)));
    }
}
