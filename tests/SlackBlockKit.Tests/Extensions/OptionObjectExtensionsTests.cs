namespace SlackBlockKit.Tests;

public class OptionObjectExtensionsTests
{
    [Fact]
    public void WithValue_ReturnsCopyOfConcreteType()
    {
        var original = new OverflowOptionObject("Docs", "docs", url: "https://example.com/docs");

        OverflowOptionObject changed = original.WithValue("help");

        Assert.Equal("docs", original.Value);
        Assert.Equal("help", changed.Value);
        Assert.Equal("https://example.com/docs", changed.Url);
    }

    [Fact]
    public void WithValue_WorksForEveryOptionType()
    {
        Assert.Equal("b", new PlainTextOptionObject("A", "a").WithValue("b").Value);
        Assert.Equal("b", new TextOptionObject("A", "a").WithValue("b").Value);
    }

    [Fact]
    public void WithValue_ThrowsWhenEmpty()
    {
        Assert.Throws<ArgumentException>(() => new PlainTextOptionObject("A", "a").WithValue(""));
    }
}
