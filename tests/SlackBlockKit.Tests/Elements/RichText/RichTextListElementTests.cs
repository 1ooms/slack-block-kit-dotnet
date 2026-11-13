namespace SlackBlockKit.Tests.Elements.RichText;

public class RichTextListElementTests
{
    private static RichTextSectionElement Item(string text) => new(new TextElement(text));

    [Fact]
    public void Constructor_SetsAllProperties()
    {
        var items = new List<RichTextSectionElement> { Item("a") };

        var list = new RichTextListElement(items, RichTextListStyle.Ordered, 1, 2, 1);

        Assert.Same(items, list.Elements);
        Assert.Equal(RichTextListStyle.Ordered, list.Style);
        Assert.Equal(1, list.Indent);
        Assert.Equal(2, list.Offset);
        Assert.Equal(1, list.Border);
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
        var json = ToJson(new RichTextListElement([Item("a")], RichTextListStyle.Ordered, 1, 2, 1));

        AssertProperties(json, "type", "elements", "style", "indent", "offset", "border");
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
        Assert.Throws<ArgumentException>(() => new RichTextListElement(Item("a")).Indent = value);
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
        Assert.Throws<ArgumentException>(() => new RichTextListElement(Item("a")).Offset = -1);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(1)]
    public void Border_AcceptsNullZeroOrOne(int? value)
    {
        Assert.Equal(value, new RichTextListElement([Item("a")], border: value).Border);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void Border_ThrowsWhenNotZeroOrOne(int value)
    {
        Assert.Throws<ArgumentException>(() => new RichTextListElement([Item("a")], border: value));
        Assert.Throws<ArgumentException>(() => new RichTextListElement(Item("a")).Border = value);
    }

    [Fact]
    public void Deserialize_ThrowsForOutOfRangeValues()
    {
        Assert.Throws<ArgumentException>(() => SlackSerializer.Deserialize<RichTextElement>(
            """{"type":"rich_text_list","style":"bullet","elements":[],"indent":9}"""));
        Assert.Throws<ArgumentException>(() => SlackSerializer.Deserialize<RichTextElement>(
            """{"type":"rich_text_list","style":"bullet","elements":[],"offset":-1}"""));
        Assert.Throws<ArgumentException>(() => SlackSerializer.Deserialize<RichTextElement>(
            """{"type":"rich_text_list","style":"bullet","elements":[],"border":2}"""));
    }
}