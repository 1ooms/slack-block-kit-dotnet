namespace SlackBlockKit.Tests;

public class MultiSelectMenuBaseExtensionsTests
{
    [Fact]
    public void FluentMethods_ReturnTheConcreteSelectType()
    {
        MultiUsersSelect select = new MultiUsersSelect("users").WithPlaceholder("Pick people").WithMaxSelectedItems(3)
            .WithConfirm("Sure?", "Really?");

        Assert.Equal("Pick people", select.Placeholder!.Text);
        Assert.Equal(3, select.MaxSelectedItems);
        Assert.Equal("Sure?", select.Confirm!.Title.Text);
    }
}
