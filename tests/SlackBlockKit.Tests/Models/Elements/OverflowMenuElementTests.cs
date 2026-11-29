namespace SlackBlockKit.Tests.Models.Elements;

public class OverflowMenuElementTests
{
    [Fact]
    public void Constructor_SetsAllProperties()
    {
        var options = new List<OverflowOptionObject> { OverflowOption("a"), OverflowOption("b") };
        var confirm = Confirm();

        var element = new OverflowMenuElement(options, "action", confirm);

        Assert.Equal(options, element.Options);
        Assert.Equal("action", element.ActionId);
        Assert.Same(confirm, element.Confirm);
        Assert.Equal("overflow", element.Type);
    }

    [Fact]
    public void Serialize_WritesAllFields()
    {
        var json = ToJson(new OverflowMenuElement([OverflowOption("a")], "action", Confirm()));

        AssertProperties(json, "type", "options", "action_id", "confirm");
        Assert.Equal("overflow", json.GetProperty("type").GetString());
        Assert.Equal("a", json.GetProperty("options")[0].GetProperty("value").GetString());
    }

    [Fact]
    public void Serialize_OmitsNullFields()
    {
        AssertProperties(ToJson(new OverflowMenuElement([OverflowOption()])), "type", "options");
    }

    [Fact]
    public void Options_ThrowsWhenNullOrEmpty()
    {
        Assert.Throws<ArgumentNullException>(() => new OverflowMenuElement(null!));
        Assert.Throws<ArgumentException>(() => new OverflowMenuElement([]));
    }

    [Fact]
    public void Options_AllowsUpTo5()
    {
        var options = Enumerable.Range(0, 5).Select(i => OverflowOption(i.ToString())).ToList();

        Assert.Equal(5, new OverflowMenuElement(options).Options.Count);

        options.Add(OverflowOption("extra"));
        Assert.Throws<ArgumentException>(() => new OverflowMenuElement(options));
    }

    [Fact]
    public void WithConfirm_Strings_CreatesDialog()
    {
        var menu = new OverflowMenuElement([OverflowOption()]).WithConfirm("Sure?", "Really?");

        Assert.Equal(("Sure?", "Confirm", "Cancel"), (menu.Confirm!.Title.Text, menu.Confirm.Confirm.Text,
            menu.Confirm.Deny.Text));
    }

    [Fact]
    public void WithOptions_Params_ReplacesOptionsAndSkipsNulls()
    {
        var option = OverflowOption("b");

        var menu = new OverflowMenuElement([OverflowOption("a")]).WithOptions(option, null);

        Assert.Same(option, Assert.Single(menu.Options));
    }

    [Fact]
    public void WithOptions_Enumerable_ReplacesOptionsAndSkipsNulls()
    {
        var option = OverflowOption("b");

        var menu = new OverflowMenuElement([OverflowOption("a")])
            .WithOptions(new List<OverflowOptionObject?> { option, null });

        Assert.Same(option, Assert.Single(menu.Options));
    }
}