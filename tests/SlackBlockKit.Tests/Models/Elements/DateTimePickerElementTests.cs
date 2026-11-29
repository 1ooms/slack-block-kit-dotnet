namespace SlackBlockKit.Tests.Models.Elements;

public class DateTimePickerElementTests
{
    private static readonly DateTimeOffset UtcDateTime = new(2024, 1, 2, 13, 5, 0, TimeSpan.Zero);

    [Fact]
    public void Constructor_SetsAllProperties()
    {
        var confirm = Confirm();
        var element = new DateTimePickerElement("action", UtcDateTime, confirm, true);

        Assert.Equal("action", element.ActionId);
        Assert.Equal(UtcDateTime, element.InitialDateTime);
        Assert.Same(confirm, element.Confirm);
        Assert.True(element.FocusOnLoad);
        Assert.Equal("datetimepicker", element.Type);
    }

    [Fact]
    public void Serialize_WritesAllFields()
    {
        var json = ToJson(new DateTimePickerElement("action", UtcDateTime, Confirm(), false));

        AssertProperties(json, "type", "action_id", "initial_date_time", "confirm", "focus_on_load");
        Assert.Equal("datetimepicker", json.GetProperty("type").GetString());
        Assert.Equal(1704200700, json.GetProperty("initial_date_time").GetInt64());
        Assert.False(json.GetProperty("focus_on_load").GetBoolean());
    }

    [Fact]
    public void Serialize_OmitsNullFields()
    {
        AssertProperties(ToJson(new DateTimePickerElement()), "type");
    }

    // The same moment expressed with different offsets must give the same timestamp,
    // independent of the time zone of the machine running the tests.
    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(-5)]
    [InlineData(13)]
    public void InitialDateTimeSeconds_UsesTheValuesOwnOffset(int offsetHours)
    {
        var moment = new DateTimeOffset(2026, 1, 1, 10, 0, 0, TimeSpan.Zero).ToOffset(TimeSpan.FromHours(offsetHours));

        Assert.Equal(1767261600, new DateTimePickerElement(initialDateTime: moment).InitialDateTimeSeconds);
    }

    [Fact]
    public void InitialDateTimeSeconds_NullClearsInitialDateTime()
    {
        var element = new DateTimePickerElement(initialDateTime: UtcDateTime) { InitialDateTimeSeconds = null };

        Assert.Null(element.InitialDateTime);
    }

    [Fact]
    public void Deserialize_RestoresInitialDateTime()
    {
        var element = SlackSerializer.Deserialize<DateTimePickerElement>(
            """{"type":"datetimepicker","action_id":"action","initial_date_time":1704200700}""")!;

        Assert.Equal(UtcDateTime, element.InitialDateTime);
        Assert.Equal(1704200700, element.InitialDateTimeSeconds);
    }

    [Fact]
    public void WithMethods_SetEveryProperty()
    {
        var confirm = Confirm();
        var dateTime = new DateTimeOffset(2026, 11, 30, 12, 0, 0, TimeSpan.Zero);

        var picker = new DateTimePickerElement("datetime")
            .WithInitialDateTime(dateTime)
            .WithConfirm(confirm)
            .WithFocusOnLoad();

        Assert.Equal(dateTime, picker.InitialDateTime);
        Assert.Same(confirm, picker.Confirm);
        Assert.True(picker.FocusOnLoad);
    }
}