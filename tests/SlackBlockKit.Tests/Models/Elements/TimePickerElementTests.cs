namespace SlackBlockKit.Tests.Models.Elements;

public class TimePickerElementTests
{
    [Fact]
    public void Constructor_SetsAllProperties()
    {
        var confirm = Confirm();
        var initial = new TimeOnly(9, 30, 0);

        var element = new TimePickerElement("action", initial, confirm, true, "Pick", TimeZoneInfo.Utc);

        Assert.Equal("action", element.ActionId);
        Assert.Equal(initial, element.InitialTime);
        Assert.Same(confirm, element.Confirm);
        Assert.True(element.FocusOnLoad);
        Assert.Equal("Pick", element.Placeholder!.Text);
        Assert.Same(TimeZoneInfo.Utc, element.Timezone);
        Assert.Equal("timepicker", element.Type);
    }

    [Fact]
    public void Serialize_WritesAllFields()
    {
        var json = ToJson(new TimePickerElement("action", new TimeOnly(21, 5, 59), Confirm(), true,
            "Pick", TimeZoneInfo.Utc));

        AssertProperties(json, "type", "action_id", "initial_time", "confirm", "focus_on_load", "placeholder",
            "timezone");
        Assert.Equal("timepicker", json.GetProperty("type").GetString());
        Assert.Equal("21:05", json.GetProperty("initial_time").GetString());
        Assert.Equal("UTC", json.GetProperty("timezone").GetString());
    }

    [Fact]
    public void Serialize_OmitsNullFields()
    {
        AssertProperties(ToJson(new TimePickerElement()), "type");
    }

    [Fact]
    public void TimezoneString_ConvertsWindowsIdToIanaId()
    {
        Assert.True(TimeZoneInfo.TryConvertIanaIdToWindowsId("Europe/Amsterdam", out var windowsId));
        var timezone = TimeZoneInfo.FindSystemTimeZoneById(windowsId!);

        var timezoneString = new TimePickerElement(timezone: timezone).TimezoneString;

        Assert.True(TimeZoneInfo.TryConvertIanaIdToWindowsId(timezoneString!, out var roundTripped));
        Assert.Equal(windowsId, roundTripped);
        Assert.Contains("/", timezoneString);
    }

    [Fact]
    public void TimezoneString_FallsBackToIdForCustomZones()
    {
        var custom = TimeZoneInfo.CreateCustomTimeZone("Custom/Zone", TimeSpan.FromHours(2), "Custom", "Custom");

        Assert.Equal("Custom/Zone", new TimePickerElement(timezone: custom).TimezoneString);
    }

    [Fact]
    public void Placeholder_ThrowsWhenTooLong()
    {
        Assert.NotNull(new TimePickerElement(placeholder: Chars(150)));
        Assert.Throws<ArgumentException>(() => new TimePickerElement(placeholder: Chars(151)));
    }

    [Fact]
    public void InitialTimeString_NullClearsInitialTime()
    {
        var element = new TimePickerElement(initialTime: new TimeOnly(21, 5)) { InitialTimeString = null };

        Assert.Null(element.InitialTime);
    }

    [Fact]
    public void TimezoneString_NullClearsTimezone()
    {
        var element = new TimePickerElement(timezone: TimeZoneInfo.Utc) { TimezoneString = null };

        Assert.Null(element.Timezone);
    }

    [Fact]
    public void TimezoneString_SetterThrowsForUnknownZone()
    {
        Assert.Throws<TimeZoneNotFoundException>(() => new TimePickerElement { TimezoneString = "Mars/Olympus_Mons" });
    }

    [Fact]
    public void Deserialize_RestoresInitialTimeAndTimezone()
    {
        var element = SlackSerializer.Deserialize<TimePickerElement>(
            """{"type":"timepicker","action_id":"action","initial_time":"09:30","timezone":"America/New_York"}""")!;

        Assert.Equal(new TimeSpan(9, 30, 0), element.InitialTime!.Value.ToTimeSpan());
        Assert.Equal("09:30", element.InitialTimeString);
        Assert.Equal("America/New_York", element.TimezoneString);
    }

    [Theory]
    [InlineData("00:00")]
    [InlineData("09:30")]
    [InlineData("23:59")]
    public void InitialTimeString_RoundTripsSlacksFormat(string value)
    {
        Assert.Equal(value, new TimePickerElement { InitialTimeString = value }.InitialTimeString);
    }

    // Only Slack's 24-hour HH:mm format is accepted.
    [Theory]
    [InlineData("9:30")]
    [InlineData("9:30 PM")]
    [InlineData("09:30:45")]
    [InlineData("24:00")]
    [InlineData("")]
    public void InitialTimeString_ThrowsForAnyOtherFormat(string value)
    {
        Assert.Throws<FormatException>(() => new TimePickerElement { InitialTimeString = value });
    }

    [Fact]
    public void WithMethods_SetEveryProperty()
    {
        var confirm = Confirm();
        var placeholder = new PlainTextObject("Pick a time");

        var picker = new TimePickerElement("time")
            .WithInitialTime(new TimeOnly(9, 30))
            .WithTimezone(TimeZoneInfo.Utc)
            .WithConfirm(confirm)
            .WithFocusOnLoad()
            .WithPlaceholder(placeholder);

        Assert.Equal(new TimeOnly(9, 30), picker.InitialTime);
        Assert.Equal(TimeZoneInfo.Utc, picker.Timezone);
        Assert.Same(confirm, picker.Confirm);
        Assert.True(picker.FocusOnLoad);
        Assert.Same(placeholder, picker.Placeholder);
    }
}