namespace SlackBlockKit.Tests.Models.Elements.MultiSelectMenu;

public class MultiUsersSelectTests
{
    [Fact]
    public void Constructor_SetsAllProperties()
    {
        var confirm = Confirm();

        var select = new MultiUsersSelect("action", ["U1", "U2"], confirm, 3, true, "Pick");

        Assert.Equal("action", select.ActionId);
        Assert.Equal(["U1", "U2"], select.InitialUsers);
        Assert.Same(confirm, select.Confirm);
        Assert.Equal(3, select.MaxSelectedItems);
        Assert.True(select.FocusOnLoad);
        Assert.Equal("Pick", select.Placeholder!.Text);
        Assert.Equal("multi_users_select", select.Type);
    }

    [Fact]
    public void Serialize_WritesAllFields()
    {
        var json = ToJson(new MultiUsersSelect("action", ["U1"], Confirm(), 3, true, "Pick"));

        AssertProperties(json, "type", "action_id", "initial_users", "confirm", "max_selected_items",
            "focus_on_load", "placeholder");
        Assert.Equal("multi_users_select", json.GetProperty("type").GetString());
        Assert.Equal("U1", json.GetProperty("initial_users")[0].GetString());
    }

    [Fact]
    public void Serialize_OmitsNullFields()
    {
        AssertProperties(ToJson(new MultiUsersSelect()), "type");
    }

    [Fact]
    public void InitialUsers_CannotExceedMaxSelectedItems()
    {
        Assert.NotNull(new MultiUsersSelect(initialUsers: ["U1", "U2"], maxSelectedItems: 2));
        Assert.Throws<ArgumentException>(() => new MultiUsersSelect(initialUsers: ["U1", "U2"], maxSelectedItems: 1));

        Assert.Throws<ArgumentException>(() =>
            new MultiUsersSelect(maxSelectedItems: 1) { InitialUsers = ["U1", "U2"] });
    }

    [Fact]
    public void MaxSelectedItems_CannotBeLoweredBelowInitialUsers()
    {
        Assert.Throws<ArgumentException>(() =>
            new MultiUsersSelect(initialUsers: ["U1", "U2"]) { MaxSelectedItems = 1 });
        Assert.Equal(2, new MultiUsersSelect(initialUsers: ["U1", "U2"]) { MaxSelectedItems = 2 }.MaxSelectedItems);
    }

    [Fact]
    public void WithMethods_SetEveryProperty()
    {
        var select = new MultiUsersSelect("users").WithInitialUsers("U1", null, "U2").WithFocusOnLoad();

        Assert.Equal(["U1", "U2"], select.InitialUsers);
        Assert.True(select.FocusOnLoad);
    }

    [Fact]
    public void WithInitialUsers_Enumerable_SkipsNulls()
    {
        var select = new MultiUsersSelect("users").WithInitialUsers(new List<string?> { "U1", null });

        Assert.Equal(["U1"], select.InitialUsers);
    }
}