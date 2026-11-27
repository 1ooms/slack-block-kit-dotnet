using static SlackBlockKit.Blocks;
using static SlackBlockKit.CompositionObjects;
using static SlackBlockKit.Elements;
using static SlackBlockKit.Elements.RichText;

namespace SlackBlockKit.Tests;

public class ElementsRichTextTests
{
    [Fact]
    public void Section_CollectsElementsAndSkipsNulls()
    {
        var section = Section(Text("Deployed by "), null, User("U123"));

        AssertSameJson(new RichTextSectionElement(new TextElement("Deployed by "), new UserElement("U123")), section);
    }

    [Fact]
    public void List_IsBulletedByDefault()
    {
        var list = List(Section(Text("One")), null, Section(Text("Two")));

        Assert.Equal(RichTextListStyle.Bullet, list.Style);
        Assert.Equal(2, list.Elements.Count);
    }

    [Fact]
    public void List_WithStyle_UsesThatStyle()
    {
        var list = List(RichTextListStyle.Ordered, Section(Text("First")));

        Assert.Equal(RichTextListStyle.Ordered, list.Style);
        Assert.Single(list.Elements);
    }

    [Fact]
    public void Quote_CollectsElementsAndSkipsNulls()
    {
        var quote = Quote(Text("Ship it"), null, Emoji("rocket"));

        AssertSameJson(new RichTextQuoteElement(new TextElement("Ship it"), new EmojiElement("rocket")), quote);
    }

    [Fact]
    public void Preformatted_CollectsTextAndLinks()
    {
        var code = Preformatted(Text("dotnet test"), null, Link("https://example.com"));

        AssertSameJson(
            new RichTextPreformattedElement(new TextElement("dotnet test"), new LinkElement("https://example.com")),
            code);
    }

    [Fact]
    public void Span_WithoutFlags_HasNoStyle()
    {
        Assert.Null(Text("plain").Style);
    }

    [Fact]
    public void Span_WithFlags_SetsOnlyThoseStyles()
    {
        var span = Text("prod", bold: true, code: true);

        AssertSameJson(new TextElement("prod", new RichTextStyle(bold: true, code: true)), span);
    }

    [Fact]
    public void Mentions_SetTheirIds()
    {
        AssertSameJson(new UserElement("U1"), User("U1"));
        AssertSameJson(new ChannelElement("C1"), Channel("C1"));
        AssertSameJson(new UsergroupElement("S1"), Usergroup("S1"));
        AssertSameJson(new TeamElement("T1"), Team("T1"));
        AssertSameJson(new BroadcastElement(BroadcastRange.Here), Broadcast(BroadcastRange.Here));
        AssertSameJson(new FileElement("F1"), FileMention("F1"));
        AssertSameJson(new CanvasElement("F2"), Canvas("F2"));
        AssertSameJson(new CanvasUserMentionElement("U2"), CanvasUserMention("U2"));
        AssertSameJson(new CanvasMessageUnfurlElement("1.2", "C2"), CanvasMessageUnfurl("1.2", "C2"));
        AssertSameJson(new MessageMentionElement("C3", "3.4"), MessageMention("C3", "3.4"));
        AssertSameJson(new AttachmentMentionElement("https://example.com/a"),
            AttachmentMention("https://example.com/a"));
        AssertSameJson(new ListRecordElement("F3"), ListRecord("F3"));
        AssertSameJson(new SalesforceDataFieldElement("R1"), SalesforceDataField("R1"));
        AssertSameJson(new WorkflowMentionElement("Wf1", "Ft1", "Deploy"), WorkflowMention("Wf1", "Ft1", "Deploy"));
        AssertSameJson(new WorkObjectMentionElement("E1", "A1", "Ticket", "https://example.com/t"),
            WorkObjectMention("E1", "A1", "Ticket", "https://example.com/t"));
    }

    [Fact]
    public void Link_SetsUrlAndText()
    {
        AssertSameJson(new LinkElement("https://example.com", "Example"), Link("https://example.com", "Example"));
    }

    [Fact]
    public void Date_Color_Tag_AndCitation_PassTheirValues()
    {
        var now = new DateTimeOffset(2026, 11, 24, 12, 0, 0, TimeSpan.Zero);
        var details = new WebCitationDetails("Example");

        AssertSameJson(new DateElement(now, "{date_short}"), Date(now, "{date_short}"));
        AssertSameJson(new ColorElement("#F405B3"), Color("#F405B3"));
        AssertSameJson(new TagElement("New", TagColor.Green), Tag("New", TagColor.Green));
        AssertSameJson(new CitationElement("https://example.com", "Example", 1, details),
            Citation("https://example.com", "Example", 1, details));
    }

    [Fact]
    public void Factories_ImportedTogether_DoNotHideEachOtherOrCommonTypes()
    {
        // Section and RichText exist in more than one place, and no factory method may hide a type people use next to
        // the factories, such as System.IO.File or the SlackIcon enum. With every factory imported, each name resolves.
        var block = RichText(Section(Text("See "), FileMention("F1")), List(Section(Text("item"))));
        var section = Section("*Markdown* section");
        var file = RemoteFile("ext-1");
        var card = Card(title: PlainText("Release")).WithIcon(SlackIcon.Star);

        Assert.Equal(2, block.Elements.Count);
        Assert.IsType<SectionBlock>(section);
        Assert.Equal("ext-1", file.ExternalId);
        Assert.Equal(SlackIcon.Star, card.SlackIcon!.Name);
        Assert.False(File.Exists("no-such-file.json"));
    }

    [Fact]
    public void EveryRichTextElement_HasAFactoryMethod()
    {
        AssertEveryModelHasAFactoryMethod(typeof(Elements.RichText),
            type => typeof(IRichTextSubElement).IsAssignableFrom(type) || type.IsSubclassOf(typeof(RichTextElement)));
    }

    private static void AssertSameJson(object expected, object actual)
    {
        Assert.Equal(SlackSerializer.Serialize(expected), SlackSerializer.Serialize(actual));
    }
}
