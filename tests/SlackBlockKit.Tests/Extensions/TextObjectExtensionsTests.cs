namespace SlackBlockKit.Tests;

public class TextObjectExtensionsTests
{
    [Fact]
    public void WithText_ReturnsCopyOfConcreteType()
    {
        var original = new PlainTextObject("Hello", emoji: true);

        PlainTextObject changed = original.WithText("Bye");

        Assert.Equal("Hello", original.Text);
        Assert.Equal("Bye", changed.Text);
        Assert.True(changed.Emoji);
    }

    [Fact]
    public void WithText_KeepsMarkdownSettings()
    {
        MarkdownTextObject changed = new MarkdownTextObject("*a*", verbatim: true).WithText("_b_");

        Assert.Equal("_b_", changed.Text);
        Assert.True(changed.Verbatim);
    }

    [Fact]
    public void WithText_ThrowsWhenEmpty()
    {
        Assert.Throws<ArgumentException>(() => new PlainTextObject("Hello").WithText(""));
    }
}
