namespace SlackBlockKit.Tests.Models.Elements;

public class RadioButtonGroupElementTests
{
    [Fact]
    public void Constructor_SetsAllProperties()
    {
        var options = new List<TextOptionObject> { TextOption("a"), TextOption("b") };
        var confirm = Confirm();

        var element = new RadioButtonGroupElement(options, "action", options[1], confirm, true);

        Assert.Equal(options, element.Options);
        Assert.Equal("action", element.ActionId);
        Assert.Same(options[1], element.InitialOption);
        Assert.Same(confirm, element.Confirm);
        Assert.True(element.FocusOnLoad);
        Assert.Equal("radio_buttons", element.Type);
    }

    [Fact]
    public void Serialize_WritesAllFields()
    {
        var options = new List<TextOptionObject> { TextOption("a"), TextOption("b") };

        var json = ToJson(new RadioButtonGroupElement(options, "action", options[0], Confirm(), false));

        AssertProperties(json, "type", "options", "action_id", "initial_option", "confirm", "focus_on_load");
        Assert.Equal("radio_buttons", json.GetProperty("type").GetString());
        Assert.Equal("a", json.GetProperty("initial_option").GetProperty("value").GetString());
    }

    [Fact]
    public void Serialize_OmitsNullFields()
    {
        AssertProperties(ToJson(new RadioButtonGroupElement([TextOption()])), "type", "options");
    }

    [Fact]
    public void Options_ThrowsWhenNullOrEmpty()
    {
        Assert.Throws<ArgumentNullException>(() => new RadioButtonGroupElement(null!));
        Assert.Throws<ArgumentException>(() => new RadioButtonGroupElement([]));
    }

    [Fact]
    public void Options_AllowsUpTo10()
    {
        var options = Enumerable.Range(0, 10).Select(i => TextOption(i.ToString())).ToList();

        Assert.Equal(10, new RadioButtonGroupElement(options).Options.Count);

        options.Add(TextOption("extra"));
        Assert.Throws<ArgumentException>(() => new RadioButtonGroupElement(options));
    }

    [Fact]
    public void InitialOption_ThrowsWhenNotInOptions()
    {
        Assert.Throws<ArgumentException>(() =>
            new RadioButtonGroupElement([TextOption("a")], initialOption: TextOption("b")));
    }

    [Fact]
    public void InitialOption_MatchesEquivalentOptionInstance()
    {
        var element = new RadioButtonGroupElement([TextOption("a")], initialOption: TextOption("a"));

        Assert.Equal("a", element.InitialOption!.Value);
    }

    [Fact]
    public void Options_InitializerRevalidatesInitialOption()
    {
        var original = new List<TextOptionObject> { TextOption("a"), TextOption("b") };

        Assert.Throws<ArgumentException>(() =>
            new RadioButtonGroupElement(original, initialOption: original[0]) { Options = [TextOption("c")] });

        var replaced = new RadioButtonGroupElement(original, initialOption: original[0])
        {
            Options = [TextOption("a"), TextOption("c")]
        };
        Assert.Equal(2, replaced.Options.Count);

        var cleared = new RadioButtonGroupElement(original, initialOption: original[0])
        {
            InitialOption = null,
            Options = [TextOption("d")]
        };
        Assert.Single(cleared.Options);
    }

    [Fact]
    public void InitialOption_SurvivesSerializationRoundTrip()
    {
        var options = new List<TextOptionObject> { TextOption("a"), TextOption("b") };
        var json = SlackSerializer.Serialize(new RadioButtonGroupElement(options, initialOption: options[1]));

        var element = SlackSerializer.Deserialize<RadioButtonGroupElement>(json);

        Assert.Equal("b", element!.InitialOption!.Value);
    }

    [Fact]
    public void WithInitialOption_Value_SelectsMatchingOption()
    {
        var radios = new RadioButtonGroupElement([TextOption("s"), TextOption("l")], "size").WithInitialOption("l");

        Assert.Equal("l", radios.InitialOption!.Value);
    }

    [Fact]
    public void WithInitialOption_UnknownValue_Throws()
    {
        var radios = new RadioButtonGroupElement([TextOption("s")], "size");

        Assert.Throws<InvalidOperationException>(() => radios.WithInitialOption("xl"));
    }

    [Fact]
    public void WithConfirm_Strings_CreatesDialog()
    {
        var radios = new RadioButtonGroupElement([TextOption("s")], "size").WithConfirm("Sure?", "Really?");

        Assert.Equal("Sure?", radios.Confirm!.Title.Text);
    }

    [Fact]
    public void WithMethods_SetEveryProperty()
    {
        var option = TextOption("b");

        var radio = new RadioButtonGroupElement([TextOption("a")], "r").WithOptions(option, null).WithFocusOnLoad();

        Assert.Same(option, Assert.Single(radio.Options));
        Assert.True(radio.FocusOnLoad);
    }

    [Fact]
    public void WithOptions_Enumerable_SkipsNulls()
    {
        var option = TextOption("b");

        var radio = new RadioButtonGroupElement([TextOption("a")], "r")
            .WithOptions(new List<TextOptionObject?> { option, null });

        Assert.Same(option, Assert.Single(radio.Options));
    }
}