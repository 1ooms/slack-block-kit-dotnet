namespace SlackBlockKit.Tests.Models.Elements.RichText;

public class RichTextPreformattedElementTests
{
    [Fact]
    public void Constructor_SetsAllProperties()
    {
        var elements = new List<IRichTextPreformattedSubElement> { new TextElement("code") };

        var element = new RichTextPreformattedElement(elements, true, "csharp");

        Assert.Equal(elements, element.Elements);
        Assert.True(element.Border);
        Assert.Equal("csharp", element.Language);
        Assert.Equal("rich_text_preformatted", element.Type);
    }

    [Fact]
    public void ParamsConstructor_CollectsElements()
    {
        var element = new RichTextPreformattedElement(new TextElement("a"), new LinkElement("https://example.com"));

        Assert.Equal(2, element.Elements.Count);
        Assert.Null(element.Border);
    }

    [Fact]
    public void Serialize_WritesAllFields()
    {
        var json = ToJson(new RichTextPreformattedElement(
            [new TextElement("code"), new LinkElement("https://example.com")], false, "python"));

        AssertProperties(json, "type", "elements", "border", "language");
        Assert.Equal(0, json.GetProperty("border").GetInt32());
        Assert.Equal("rich_text_preformatted", json.GetProperty("type").GetString());
        Assert.Equal(["text", "link"],
            json.GetProperty("elements").EnumerateArray().Select(e => e.GetProperty("type").GetString()));
        Assert.Equal("python", json.GetProperty("language").GetString());
    }

    [Fact]
    public void Serialize_OmitsNullFields()
    {
        AssertProperties(ToJson(new RichTextPreformattedElement(new TextElement("code"))), "type", "elements");
    }

    [Fact]
    public void Elements_ThrowsWhenNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new RichTextPreformattedElement((List<IRichTextPreformattedSubElement>)null!));
    }

    [Fact]
    public void RoundTrip_PreservesSubElementTypes()
    {
        var element = RoundTrip(new RichTextPreformattedElement(new TextElement("a"),
            new LinkElement("https://example.com")));

        Assert.IsType<TextElement>(element.Elements[0]);
        Assert.IsType<LinkElement>(element.Elements[1]);
    }

    [Fact]
    public void BorderInt_MapsBorderToZeroOrOne()
    {
        var element = new RichTextPreformattedElement([new TextElement("a")], true);
        Assert.Equal(1, element.BorderInt);

        Assert.False(new RichTextPreformattedElement([new TextElement("a")], true) { BorderInt = 0 }.Border);
    }

    [Fact]
    public void Add_AppendsElement()
    {
        Assert.Single(new RichTextPreformattedElement([]).Add(new TextElement("code")).Elements);
    }

    [Fact]
    public void WithMethods_SetEveryProperty()
    {
        var text = new TextElement("New");

        var element = new RichTextPreformattedElement(new TextElement("Old"))
            .WithElements(text, null)
            .WithBorder()
            .WithLanguage("csharp");

        Assert.Same(text, Assert.Single(element.Elements));
        Assert.True(element.Border);
        Assert.Equal("csharp", element.Language);
    }

    [Fact]
    public void WithElements_Enumerable_SkipsNulls()
    {
        var text = new TextElement("New");

        var element = new RichTextPreformattedElement(new TextElement("Old"))
            .WithElements(new List<IRichTextPreformattedSubElement?> { text, null });

        Assert.Same(text, Assert.Single(element.Elements));
    }
}