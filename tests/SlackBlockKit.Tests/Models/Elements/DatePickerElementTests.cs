namespace SlackBlockKit.Tests.Models.Elements;

public class DatePickerElementTests
{
    [Fact]
    public void Constructor_SetsAllProperties()
    {
        var confirm = Confirm();
        var element = new DatePickerElement("action", new DateOnly(2024, 3, 9), confirm, true, "Pick");

        Assert.Equal("action", element.ActionId);
        Assert.Equal(new DateOnly(2024, 3, 9), element.InitialDate);
        Assert.Same(confirm, element.Confirm);
        Assert.True(element.FocusOnLoad);
        Assert.Equal("Pick", element.Placeholder!.Text);
        Assert.Equal("datepicker", element.Type);
    }

    [Fact]
    public void Serialize_WritesAllFields()
    {
        var json = ToJson(new DatePickerElement("action", new DateOnly(2024, 3, 9), Confirm(), true,
            "Pick"));

        AssertProperties(json, "type", "action_id", "initial_date", "confirm", "focus_on_load", "placeholder");
        Assert.Equal("datepicker", json.GetProperty("type").GetString());
        Assert.Equal("2024-03-09", json.GetProperty("initial_date").GetString());
        Assert.Equal("Pick", TextOf(json, "placeholder"));
    }

    [Fact]
    public void Serialize_OmitsNullFields()
    {
        AssertProperties(ToJson(new DatePickerElement()), "type");
    }

    [Fact]
    public void Placeholder_ThrowsWhenTooLong()
    {
        Assert.NotNull(new DatePickerElement(placeholder: Chars(150)));
        Assert.Throws<ArgumentException>(() => new DatePickerElement(placeholder: Chars(151)));
    }

    [Fact]
    public void InitialDateString_NullClearsInitialDate()
    {
        var element = new DatePickerElement(initialDate: new DateOnly(2026, 11, 11)) { InitialDateString = null };

        Assert.Null(element.InitialDate);
    }

    [Fact]
    public void Deserialize_RestoresInitialDate()
    {
        var element = SlackSerializer.Deserialize<DatePickerElement>(
            """{"type":"datepicker","action_id":"action","initial_date":"2024-03-09"}""")!;

        Assert.Equal(new DateOnly(2024, 3, 9), element.InitialDate);
        Assert.Equal("2024-03-09", element.InitialDateString);
    }

    [Theory]
    [InlineData("0001-01-01")]
    [InlineData("2024-02-29")]
    [InlineData("9999-12-31")]
    public void InitialDateString_RoundTripsSlacksFormat(string value)
    {
        Assert.Equal(value, new DatePickerElement { InitialDateString = value }.InitialDateString);
    }

    // Only Slack's yyyy-MM-dd format is accepted, and only for dates that exist.
    [Theory]
    [InlineData("2026-11-11T23:30:00Z")]
    [InlineData("11/12/2026")]
    [InlineData("2026-1-5")]
    [InlineData("2026-02-30")]
    [InlineData("2023-02-29")]
    [InlineData(" 2026-11-11")]
    [InlineData("")]
    public void InitialDateString_ThrowsForAnyOtherFormat(string value)
    {
        Assert.Throws<FormatException>(() => new DatePickerElement { InitialDateString = value });
    }

    [Fact]
    public void WithMethods_SetEveryProperty()
    {
        var confirm = Confirm();
        var placeholder = new PlainTextObject("Pick a date");

        var picker = new DatePickerElement("date")
            .WithInitialDate(new DateOnly(2026, 11, 30))
            .WithConfirm(confirm)
            .WithFocusOnLoad()
            .WithPlaceholder(placeholder);

        Assert.Equal(new DateOnly(2026, 11, 30), picker.InitialDate);
        Assert.Same(confirm, picker.Confirm);
        Assert.True(picker.FocusOnLoad);
        Assert.Same(placeholder, picker.Placeholder);
    }
}