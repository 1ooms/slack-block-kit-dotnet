namespace SlackBlockKit.Tests;

public class ElementsTests
{
    [Fact]
    public void Button_SetsTextAndActionId()
    {
        var button = Elements.Button("Approve", "approve");

        Assert.Equal(("Approve", "approve"), (button.Text.Text, button.ActionId));
        Assert.Null(button.Style);
    }

    [Fact]
    public void Button_FluentMethods_StyleTheButton()
    {
        var button = Elements.Button("Approve", "approve").Primary().WithValue("123");

        Assert.Equal((ButtonStyle.Primary, "123"), (button.Style!.Value, button.Value));
        Assert.Equal(ButtonStyle.Danger, button.Danger().Style);
    }

    [Fact]
    public void Checkboxes_CollectsOptionsAndSkipsNulls()
    {
        var checkboxes = Elements.Checkboxes("toppings", CompositionObjects.TextOption("Cheese", "cheese"), null);

        Assert.Equal("toppings", checkboxes.ActionId);
        Assert.Equal("cheese", Assert.Single(checkboxes.Options).Value);
    }

    [Fact]
    public void ElementsWithRequiredOptions_WithoutOptions_ThrowAtTheCallSite()
    {
        Assert.Throws<ArgumentException>(() => Elements.Checkboxes("c"));
        Assert.Throws<ArgumentException>(() => Elements.RadioButtonGroup("r"));
        Assert.Throws<ArgumentException>(() => Elements.Overflow("o"));
        Assert.Throws<ArgumentException>(() => Elements.StaticSelect("s", "Pick one"));
        Assert.Throws<ArgumentException>(() => Elements.MultiStaticSelect("m", "Pick some"));
    }

    [Fact]
    public void RadioButtons_CollectsOptions()
    {
        var radios = Elements.RadioButtonGroup("size", CompositionObjects.TextOption("Small", "s"),
            CompositionObjects.TextOption("Large", "l"));

        Assert.Equal(["s", "l"], radios.Options.Select(o => o.Value));
    }

    [Fact]
    public void Overflow_CollectsOptionsAndSkipsNulls()
    {
        var overflow = Elements.Overflow("more", CompositionObjects.OverflowOption("Edit", "edit"), null,
            CompositionObjects.OverflowOption("Docs", "docs", url: "https://example.com/docs"));

        Assert.Equal([null, "https://example.com/docs"], overflow.Options.Select(o => o.Url));
    }

    [Fact]
    public void StaticSelect_SetsPlaceholderAndOptions()
    {
        var select = Elements.StaticSelect("crust", "Select crust", CompositionObjects.PlainTextOption("Thin", "thin"));

        Assert.Equal(("crust", "Select crust"), (select.ActionId, select.Placeholder!.Text));
        Assert.Single(select.Options!);
    }

    [Fact]
    public void StaticSelect_OptionGroups_SetsGroups()
    {
        var select = Elements.StaticSelect("crust", "Select crust",
            [CompositionObjects.OptionGroup("Classic", CompositionObjects.PlainTextOption("Thin", "thin"))]);

        Assert.Null(select.Options);
        Assert.Equal("Classic", Assert.Single(select.OptionGroups!).Label.Text);
    }

    [Fact]
    public void MultiStaticSelect_SetsOptionsOrGroups()
    {
        var withOptions = Elements.MultiStaticSelect("tags", "Tags", CompositionObjects.PlainTextOption("A", "a"));
        var withGroups = Elements.MultiStaticSelect("tags", "Tags",
            [CompositionObjects.OptionGroup("G", CompositionObjects.PlainTextOption("B", "b"))]);

        Assert.Single(withOptions.Options!);
        Assert.Single(withGroups.OptionGroups!);
    }

    [Fact]
    public void Inputs_SetActionIdAndPlaceholder()
    {
        Assert.Equal(("date", "Pick a day"),
            (Elements.DatePicker("date", "Pick a day").ActionId,
                Elements.DatePicker("date", "Pick a day").Placeholder!.Text));
        Assert.Null(Elements.DatePicker().Placeholder);
        Assert.Equal("Your name", Elements.PlainTextInput("name", "Your name").Placeholder!.Text);
        Assert.Null(Elements.PlainTextInput("name").Placeholder);
        Assert.Equal("when", Elements.DateTimePicker("when").ActionId);
        Assert.Equal("at", Elements.TimePicker("at").ActionId);
        Assert.Equal("email", Elements.EmailInput("email").ActionId);
        Assert.Equal("url", Elements.UrlInput("url").ActionId);
        Assert.Equal("notes", Elements.RichTextInput("notes").ActionId);
        Assert.Equal("upload", Elements.FileInput("upload").ActionId);
        Assert.True(Elements.NumberInput(isDecimal: true, "amount").IsDecimalAllowed);
    }

    [Fact]
    public void Selects_SetActionIdAndPlaceholder()
    {
        SelectMenuBase[] selects =
        [
            Elements.UsersSelect("a", "Pick"), Elements.ChannelsSelect("a", "Pick"),
            Elements.ConversationsSelect("a", "Pick"), Elements.ExternalSelect("a", "Pick")
        ];
        MultiSelectMenuBase[] multiSelects =
        [
            Elements.MultiUsersSelect("a", "Pick"), Elements.MultiChannelsSelect("a", "Pick"),
            Elements.MultiConversationsSelect("a", "Pick"), Elements.MultiExternalSelect("a", "Pick")
        ];

        Assert.All(selects, s => Assert.Equal(("a", "Pick"), (s.ActionId, s.Placeholder!.Text)));
        Assert.All(multiSelects, s => Assert.Equal(("a", "Pick"), (s.ActionId, s.Placeholder!.Text)));
    }

    [Fact]
    public void IconButton_SetsIconTextAndActionId()
    {
        var button = Elements.IconButton(IconButtonIcon.Trash, "Delete", "delete");

        Assert.Equal((IconButtonIcon.Trash, "Delete", "delete"), (button.Icon, button.Text.Text, button.ActionId));
    }

    [Fact]
    public void FeedbackButtons_SetsBothButtons()
    {
        var fromStrings = Elements.FeedbackButtons("feedback", "Good", "good", "Bad", "bad");
        var fromObjects = Elements.FeedbackButtons("feedback", new FeedbackButtonObject("Good", "good"),
            new FeedbackButtonObject("Bad", "bad"));

        Assert.Equal(("good", "bad"), (fromStrings.PositiveButton.Value, fromStrings.NegativeButton.Value));
        Assert.Equal(SlackSerializer.Serialize(fromObjects), SlackSerializer.Serialize(fromStrings));
    }

    [Fact]
    public void ImageFromUrl_SetsAltTextAndUrl()
    {
        var image = Elements.ImageFromUrl("Logo", "https://example.com/logo.png");

        Assert.Equal(("Logo", "https://example.com/logo.png"), (image.AltText, image.ImageUrl));
        Assert.Null(image.SlackFile);
    }

    [Fact]
    public void ImageFromSlackFile_SetsAltTextAndFile()
    {
        var file = CompositionObjects.SlackFileFromId("F0123ABCD");

        var image = Elements.ImageFromSlackFile("Logo", file);

        Assert.Equal("Logo", image.AltText);
        Assert.Same(file, image.SlackFile);
        Assert.Null(image.ImageUrl);
    }

    [Fact]
    public void UrlSource_SetsUrlAndText()
    {
        var source = Elements.UrlSource("https://example.com/runbook", "Runbook");

        Assert.Equal(("https://example.com/runbook", "Runbook"), (source.Url, source.Text));
    }

    [Fact]
    public void WorkflowButton_SetsTextWorkflowAndActionId()
    {
        var workflow = CompositionObjects.Workflow("https://slack.com/shortcuts/Ft0123/abc");

        var button = Elements.WorkflowButton("Deploy", workflow, "run_deploy");

        Assert.Equal(("Deploy", "run_deploy"), (button.Text.Text, button.ActionId));
        Assert.Same(workflow, button.Workflow);
    }

    [Fact]
    public void Section_CollectsElementsAndSkipsNulls()
    {
        var section = Elements.RichTextSection(Elements.Text("Deployed by "), null, Elements.User("U123"));

        AssertSameJson(new RichTextSectionElement(new TextElement("Deployed by "), new UserElement("U123")), section);
    }

    [Fact]
    public void List_IsBulletedByDefault()
    {
        var list = Elements.RichTextList(Elements.RichTextSection(Elements.Text("One")), null,
            Elements.RichTextSection(Elements.Text("Two")));

        Assert.Equal(RichTextListStyle.Bullet, list.Style);
        Assert.Equal(2, list.Elements.Count);
    }

    [Fact]
    public void List_WithStyle_UsesThatStyle()
    {
        var list = Elements.RichTextList(RichTextListStyle.Ordered, Elements.RichTextSection(Elements.Text("First")));

        Assert.Equal(RichTextListStyle.Ordered, list.Style);
        Assert.Single(list.Elements);
    }

    [Fact]
    public void Quote_CollectsElementsAndSkipsNulls()
    {
        var quote = Elements.RichTextQuote(Elements.Text("Ship it"), null, Elements.Emoji("rocket"));

        AssertSameJson(new RichTextQuoteElement(new TextElement("Ship it"), new EmojiElement("rocket")), quote);
    }

    [Fact]
    public void Preformatted_CollectsTextAndLinks()
    {
        var code = Elements.RichTextPreformatted(Elements.Text("dotnet test"), null,
            Elements.Link("https://example.com"));

        AssertSameJson(
            new RichTextPreformattedElement(new TextElement("dotnet test"), new LinkElement("https://example.com")),
            code);
    }

    [Fact]
    public void Span_WithoutFlags_HasNoStyle()
    {
        Assert.Null(Elements.Text("plain").Style);
    }

    [Fact]
    public void Span_WithFlags_SetsOnlyThoseStyles()
    {
        var span = Elements.Text("prod", bold: true, code: true);

        AssertSameJson(new TextElement("prod", new RichTextStyle(bold: true, code: true)), span);
    }

    [Fact]
    public void Mentions_SetTheirIds()
    {
        AssertSameJson(new UserElement("U1"), Elements.User("U1"));
        AssertSameJson(new ChannelElement("C1"), Elements.Channel("C1"));
        AssertSameJson(new UsergroupElement("S1"), Elements.Usergroup("S1"));
        AssertSameJson(new TeamElement("T1"), Elements.Team("T1"));
        AssertSameJson(new BroadcastElement(BroadcastRange.Here), Elements.Broadcast(BroadcastRange.Here));
        AssertSameJson(new FileElement("F1"), Elements.FileMention("F1"));
        AssertSameJson(new CanvasElement("F2"), Elements.Canvas("F2"));
        AssertSameJson(new CanvasUserMentionElement("U2"), Elements.CanvasUserMention("U2"));
        AssertSameJson(new CanvasMessageUnfurlElement("1.2", "C2"), Elements.CanvasMessageUnfurl("1.2", "C2"));
        AssertSameJson(new MessageMentionElement("C3", "3.4"), Elements.MessageMention("C3", "3.4"));
        AssertSameJson(new AttachmentMentionElement("https://example.com/a"),
            Elements.AttachmentMention("https://example.com/a"));
        AssertSameJson(new ListRecordElement("F3"), Elements.ListRecord("F3"));
        AssertSameJson(new SalesforceDataFieldElement("R1"), Elements.SalesforceDataField("R1"));
        AssertSameJson(new WorkflowMentionElement("Wf1", "Ft1", "Deploy"),
            Elements.WorkflowMention("Wf1", "Ft1", "Deploy"));
        AssertSameJson(new WorkObjectMentionElement("E1", "A1", "Ticket", "https://example.com/t"),
            Elements.WorkObjectMention("E1", "A1", "Ticket", "https://example.com/t"));
    }

    [Fact]
    public void Link_SetsUrlAndText()
    {
        AssertSameJson(new LinkElement("https://example.com", "Example"),
            Elements.Link("https://example.com", "Example"));
    }

    [Fact]
    public void Date_Color_Tag_AndCitation_PassTheirValues()
    {
        var now = new DateTimeOffset(2026, 11, 24, 12, 0, 0, TimeSpan.Zero);
        var details = new WebCitationDetails("Example");

        AssertSameJson(new DateElement(now, "{date_short}"), Elements.Date(now, "{date_short}"));
        AssertSameJson(new ColorElement("#F405B3"), Elements.Color("#F405B3"));
        AssertSameJson(new TagElement("New", TagColor.Green), Elements.Tag("New", TagColor.Green));
        AssertSameJson(new CitationElement("https://example.com", "Example", 1, details),
            Elements.Citation("https://example.com", "Example", 1, details));
    }

    [Fact]
    public void EveryElement_HasAFactoryMethod()
    {
        AssertEveryModelHasAFactoryMethod(typeof(Elements),
            type => type.IsSubclassOf(typeof(Element)) && !typeof(IRichTextSubElement).IsAssignableFrom(type));
    }

    private static void AssertSameJson(object expected, object actual)
    {
        Assert.Equal(SlackSerializer.Serialize(expected), SlackSerializer.Serialize(actual));
    }
}