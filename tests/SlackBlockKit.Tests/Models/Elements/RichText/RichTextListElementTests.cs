namespace SlackBlockKit.Tests.Models.Elements.RichText;

public class RichTextListElementTests
{
    private static RichTextSectionElement Item(string text) => new(new TextElement(text));

    [Fact]
    public void Constructor_SetsAllProperties()
    {
        var items = new List<RichTextSectionElement> { Item("a") };

        var list = new RichTextListElement(items, RichTextListStyle.Ordered, 1, 2, true);

        Assert.Equal(items, list.Elements);
        Assert.Equal(RichTextListStyle.Ordered, list.Style);
        Assert.Equal(1, list.Indent);
        Assert.Equal(2, list.Offset);
        Assert.True(list.Border);
        Assert.Equal("rich_text_list", list.Type);
    }

    [Fact]
    public void ParamsConstructor_DefaultsToBulletStyle()
    {
        var list = new RichTextListElement(Item("a"), Item("b"));

        Assert.Equal(RichTextListStyle.Bullet, list.Style);
        Assert.Equal(2, list.Elements.Count);
    }

    [Fact]
    public void StyleParamsConstructor_SetsStyle()
    {
        var list = new RichTextListElement(RichTextListStyle.Ordered, Item("a"));

        Assert.Equal(RichTextListStyle.Ordered, list.Style);
        Assert.Single(list.Elements);
    }

    [Fact]
    public void Serialize_WritesAllFields()
    {
        var json = ToJson(new RichTextListElement([Item("a")], RichTextListStyle.Ordered, 1, 2, true));

        AssertProperties(json, "type", "elements", "style", "indent", "offset", "border");
        Assert.Equal(1, json.GetProperty("border").GetInt32());
        Assert.Equal("rich_text_list", json.GetProperty("type").GetString());
        Assert.Equal("ordered", json.GetProperty("style").GetString());
        Assert.Equal("rich_text_section", json.GetProperty("elements")[0].GetProperty("type").GetString());
    }

    [Fact]
    public void Serialize_OmitsNullFields()
    {
        var json = ToJson(new RichTextListElement(Item("a")));

        AssertProperties(json, "type", "elements", "style");
        Assert.Equal("bullet", json.GetProperty("style").GetString());
    }

    [Fact]
    public void Elements_ThrowsWhenNull()
    {
        Assert.Throws<ArgumentNullException>(() => new RichTextListElement((List<RichTextSectionElement>)null!));
    }

    [Fact]
    public void RoundTrip_PreservesValues()
    {
        var list = RoundTrip(new RichTextListElement([Item("a"), Item("b")], RichTextListStyle.Ordered, indent: 1));

        Assert.Equal(RichTextListStyle.Ordered, list.Style);
        Assert.Equal(1, list.Indent);
        Assert.Equal("b", Assert.IsType<TextElement>(list.Elements[1].Elements[0]).Text);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(4)]
    [InlineData(8)]
    public void Indent_AcceptsNullOrZeroToEight(int? value)
    {
        Assert.Equal(value, new RichTextListElement([Item("a")], indent: value).Indent);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(9)]
    public void Indent_ThrowsWhenOutsideZeroToEight(int value)
    {
        Assert.Throws<ArgumentException>(() => new RichTextListElement([Item("a")], indent: value));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(1000)]
    public void Offset_AcceptsNullOrZeroOrMore(int? value)
    {
        Assert.Equal(value, new RichTextListElement([Item("a")], offset: value).Offset);
    }

    [Fact]
    public void Offset_ThrowsWhenNegative()
    {
        Assert.Throws<ArgumentException>(() => new RichTextListElement([Item("a")], offset: -1));
    }

    [Fact]
    public void Deserialize_ThrowsForOutOfRangeValues()
    {
        Assert.Throws<ArgumentException>(() => SlackSerializer.Deserialize<RichTextElement>(
            """{"type":"rich_text_list","style":"bullet","elements":[],"indent":9}"""));
        Assert.Throws<ArgumentException>(() => SlackSerializer.Deserialize<RichTextElement>(
            """{"type":"rich_text_list","style":"bullet","elements":[],"offset":-1}"""));
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    public void Deserialize_ReadsBorderAsBool(int json, bool expected)
    {
        var list = Assert.IsType<RichTextListElement>(SlackSerializer.Deserialize<RichTextElement>(
            $$"""{"type":"rich_text_list","style":"bullet","elements":[],"border":{{json}}}"""));

        Assert.Equal(expected, list.Border);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData(false, 0)]
    [InlineData(true, 1)]
    public void BorderInt_IsBorderAsZeroOrOne(bool? border, int? expected)
    {
        Assert.Equal(expected, new RichTextListElement([Item("a")], border: border).BorderInt);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData(0, false)]
    [InlineData(1, true)]
    public void BorderInt_SetterUpdatesBorder(int? value, bool? expected)
    {
        Assert.Equal(expected, new RichTextListElement([Item("a")], border: true) { BorderInt = value }.Border);
    }

    // Slack only sends 0 or 1, but any other non-zero value is deliberately read as a border rather than rejected.
    [Theory]
    [InlineData(2)]
    [InlineData(-1)]
    [InlineData(100)]
    public void Deserialize_ReadsNonZeroBorderAsTrue(int json)
    {
        var list = Assert.IsType<RichTextListElement>(SlackSerializer.Deserialize<RichTextElement>(
            $$"""{"type":"rich_text_list","style":"bullet","elements":[],"border":{{json}}}"""));

        Assert.True(list.Border);
        Assert.Equal(1, list.BorderInt);
    }

    [Fact]
    public void WithMethods_SetEveryProperty()
    {
        var section = new RichTextSectionElement(new TextElement("New"));

        var list = new RichTextListElement(new RichTextSectionElement(new TextElement("Old")))
            .WithStyle(RichTextListStyle.Ordered)
            .WithElements(section, null)
            .WithIndent(1)
            .WithOffset(2)
            .WithBorder();

        Assert.Equal(RichTextListStyle.Ordered, list.Style);
        Assert.Same(section, Assert.Single(list.Elements));
        Assert.Equal(1, list.Indent);
        Assert.Equal(2, list.Offset);
        Assert.True(list.Border);
    }

    [Fact]
    public void WithElements_Enumerable_SkipsNulls()
    {
        var section = new RichTextSectionElement(new TextElement("New"));

        var list = new RichTextListElement(new RichTextSectionElement(new TextElement("Old")))
            .WithElements(new List<RichTextSectionElement?> { section, null });

        Assert.Same(section, Assert.Single(list.Elements));
    }
}