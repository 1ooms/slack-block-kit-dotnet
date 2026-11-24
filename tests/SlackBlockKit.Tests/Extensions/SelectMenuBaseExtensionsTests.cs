namespace SlackBlockKit.Tests;

public class SelectMenuBaseExtensionsTests
{
    [Fact]
    public void FluentMethods_ReturnTheConcreteSelectType()
    {
        UsersSelect select = new UsersSelect("user").WithPlaceholder("Pick someone").WithFocusOnLoad()
            .WithConfirm("Sure?", "Really?");

        Assert.Equal("Pick someone", select.Placeholder!.Text);
        Assert.True(select.FocusOnLoad);
        Assert.Equal("Sure?", select.Confirm!.Title.Text);
    }
}
