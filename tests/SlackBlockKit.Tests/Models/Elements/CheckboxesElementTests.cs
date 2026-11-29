namespace SlackBlockKit.Tests.Models.Elements;

public class CheckboxesElementTests
{
    [Fact]
    public void Constructor_SetsAllProperties()
    {
        var options = new List<TextOptionObject> { TextOption("a"), TextOption("b") };
        var confirm = Confirm();

        var element = new CheckboxesElement(options, "action", true, [options[0]], confirm, ["U1"]);

        Assert.Equal(options, element.Options);
        Assert.Equal("action", element.ActionId);
        Assert.True(element.FocusOnLoad);
        Assert.Single(element.InitialOptions!);
        Assert.Same(confirm, element.Confirm);
        Assert.Equal(["U1"], element.VisibleToUserIds);
        Assert.Equal("checkboxes", element.Type);
    }

    [Fact]
    public void Serialize_WritesAllFields()
    {
        var options = new List<TextOptionObject> { TextOption("a"), TextOption("b") };

        var json = ToJson(new CheckboxesElement(options, "action", true, [options[1]], Confirm(), ["U1"]));

        AssertProperties(json, "type", "options", "action_id", "focus_on_load", "initial_options", "confirm",
            "visible_to_user_ids");
        Assert.Equal("checkboxes", json.GetProperty("type").GetString());
        Assert.Equal(2, json.GetProperty("options").GetArrayLength());
        Assert.Equal("b", json.GetProperty("initial_options")[0].GetProperty("value").GetString());
        Assert.Equal("U1", json.GetProperty("visible_to_user_ids")[0].GetString());
    }

    [Fact]
    public void Serialize_OmitsNullFields()
    {
        AssertProperties(ToJson(new CheckboxesElement([TextOption()])), "type", "options");
    }

    [Fact]
    public void Options_ThrowsWhenNullOrEmpty()
    {
        Assert.Throws<ArgumentNullException>(() => new CheckboxesElement(null!));
        Assert.Throws<ArgumentException>(() => new CheckboxesElement([]));
    }

    [Fact]
    public void Options_AllowsUpTo10()
    {
        var options = Enumerable.Range(0, 10).Select(i => TextOption(i.ToString())).ToList();

        Assert.Equal(10, new CheckboxesElement(options).Options.Count);

        options.Add(TextOption("extra"));
        Assert.Throws<ArgumentException>(() => new CheckboxesElement(options));
    }

    [Fact]
    public void InitialOptions_ThrowsWhenNotInOptions()
    {
        Assert.Throws<ArgumentException>(() =>
            new CheckboxesElement([TextOption("a")], initialOptions: [TextOption("b")]));
    }

    [Fact]
    public void InitialOptions_AllowsUpTo10()
    {
        var initialOptions = Enumerable.Range(0, 10).Select(_ => TextOption("a")).ToList();

        Assert.Equal(10,
            new CheckboxesElement([TextOption("a")], initialOptions: initialOptions).InitialOptions!.Count);

        initialOptions.Add(TextOption("a"));
        Assert.Throws<ArgumentException>(() =>
            new CheckboxesElement([TextOption("a")], initialOptions: initialOptions));
    }

    [Fact]
    public void InitialOptions_MatchesEquivalentOptionInstances()
    {
        var element = new CheckboxesElement([TextOption("a")], initialOptions: [TextOption("a")]);

        Assert.Single(element.InitialOptions!);
    }

    [Fact]
    public void Options_InitializerRevalidatesInitialOptions()
    {
        var original = new List<TextOptionObject> { TextOption("a"), TextOption("b") };

        Assert.Throws<ArgumentException>(() =>
            new CheckboxesElement(original, initialOptions: [original[0]]) { Options = [TextOption("c")] });

        var replaced = new CheckboxesElement(original, initialOptions: [original[0]])
        {
            Options = [TextOption("a"), TextOption("c")]
        };
        Assert.Equal(2, replaced.Options.Count);

        var cleared = new CheckboxesElement(original, initialOptions: [original[0]])
        {
            InitialOptions = null,
            Options = [TextOption("d")]
        };
        Assert.Single(cleared.Options);
    }

    [Fact]
    public void WithInitialOptions_Values_SelectsMatchingOptionsInOrderWithoutDuplicates()
    {
        var checkboxes = new CheckboxesElement([TextOption("a"), TextOption("b")], "c")
            .WithInitialOptions("b", "a", "b");

        Assert.Equal(["b", "a"], checkboxes.InitialOptions!.Select(o => o.Value));
    }

    [Fact]
    public void WithInitialOptions_NoValues_ClearsSelection()
    {
        var checkboxes = new CheckboxesElement([TextOption("a")], "c").WithInitialOptions("a")
            .WithInitialOptions(Array.Empty<string>());

        Assert.Null(checkboxes.InitialOptions);
    }

    [Fact]
    public void WithInitialOptions_UnknownValue_Throws()
    {
        var checkboxes = new CheckboxesElement([TextOption("a")], "c");

        Assert.Throws<InvalidOperationException>(() => checkboxes.WithInitialOptions("missing"));
    }

    [Fact]
    public void WithVisibleToUserIdsAndWithConfirm_SetProperties()
    {
        var checkboxes = new CheckboxesElement([TextOption("a")], "c").WithVisibleToUserIds("U1").WithConfirm("T", "X");

        Assert.Equal(["U1"], checkboxes.VisibleToUserIds!);
        Assert.Equal("T", checkboxes.Confirm!.Title.Text);
    }

    [Fact]
    public void WithMethods_SetEveryProperty()
    {
        var option = TextOption("b");

        var checkboxes = new CheckboxesElement([TextOption("a")], "c")
            .WithOptions(option, null)
            .WithInitialOptions(option, null)
            .WithFocusOnLoad();

        Assert.Same(option, Assert.Single(checkboxes.Options));
        Assert.Same(option, Assert.Single(checkboxes.InitialOptions!));
        Assert.True(checkboxes.FocusOnLoad);
    }

    [Fact]
    public void WithOptions_Enumerable_SkipsNulls()
    {
        var option = TextOption("b");

        var checkboxes = new CheckboxesElement([TextOption("a")], "c")
            .WithOptions(new List<TextOptionObject?> { option, null });

        Assert.Same(option, Assert.Single(checkboxes.Options));
    }
}