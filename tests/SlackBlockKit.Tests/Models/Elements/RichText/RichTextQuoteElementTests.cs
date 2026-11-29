namespace SlackBlockKit.Tests.Models.Elements.RichText;

public class RichTextQuoteElementTests
{
    [Fact]
    public void Constructor_SetsAllProperties()
    {
        var elements = new List<IRichTextSubElement> { new TextElement("quote") };

        var element = new RichTextQuoteElement(elements, true);

        Assert.Equal(elements, element.Elements);
        Assert.True(element.Border);
        Assert.Equal("rich_text_quote", element.Type);
    }

    [Fact]
    public void ParamsConstructor_CollectsElements()
    {
        var element = new RichTextQuoteElement(new TextElement("a"), new UserElement("U1"));

        Assert.Equal(2, element.Elements.Count);
    }

    [Fact]
    public void Serialize_WritesAllFields()
    {
        var json = ToJson(new RichTextQuoteElement([new TextElement("quote"), new UserElement("U1")], true));

        AssertProperties(json, "type", "elements", "border");
        Assert.Equal(1, json.GetProperty("border").GetInt32());
        Assert.Equal("rich_text_quote", json.GetProperty("type").GetString());
        Assert.Equal(["text", "user"],
            json.GetProperty("elements").EnumerateArray().Select(e => e.GetProperty("type").GetString()));
    }

    [Fact]
    public void Serialize_OmitsNullFields()
    {
        AssertProperties(ToJson(new RichTextQuoteElement(new TextElement("q"))), "type", "elements");
    }

    [Fact]
    public void Elements_ThrowsWhenNull()
    {
        Assert.Throws<ArgumentNullException>(() => new RichTextQuoteElement((List<IRichTextSubElement>)null!));
    }

    [Fact]
    public void Serialize_AsRichTextElement_WritesDiscriminatorOnce()
    {
        var json = ToJson(new List<RichTextElement> { new RichTextQuoteElement(new TextElement("q")) })[0];

        AssertProperties(json, "type", "elements");
    }

    [Fact]
    public void BorderInt_MapsBorderToZeroOrOne()
    {
        var element = new RichTextQuoteElement([new TextElement("a")], true);
        Assert.Equal(1, element.BorderInt);

        Assert.False(new RichTextQuoteElement([new TextElement("a")], true) { BorderInt = 0 }.Border);
    }

    [Fact]
    public void Add_AppendsElement()
    {
        Assert.Single(new RichTextQuoteElement([]).Add(new UserElement("U1")).Elements);
    }

    [Fact]
    public void WithMethods_SetEveryProperty()
    {
        var text = new TextElement("New");

        var quote = new RichTextQuoteElement(new TextElement("Old")).WithElements(text, null).WithBorder();

        Assert.Same(text, Assert.Single(quote.Elements));
        Assert.True(quote.Border);
    }

    [Fact]
    public void WithElements_Enumerable_SkipsNulls()
    {
        var text = new TextElement("New");

        var quote = new RichTextQuoteElement(new TextElement("Old"))
            .WithElements(new List<IRichTextSubElement?> { text, null });

        Assert.Same(text, Assert.Single(quote.Elements));
    }
}