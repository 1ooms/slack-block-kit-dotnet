namespace SlackBlockKit.Tests.Models.Surfaces;

public class ModalSurfaceTests
{
    [Fact]
    public void TextObjectConstructor_SetsProperties()
    {
        var title = new PlainTextObject("Title");
        List<IModalBlock> blocks = [new HeaderBlock("Header")];

        var modal = new ModalSurface(title, blocks, new PlainTextObject("Submit"), new PlainTextObject("Close"),
            "callback", "metadata", true, false, "external", true);

        Assert.Same(title, modal.Title);
        Assert.Equal(blocks, modal.Blocks);
        Assert.Equal("Submit", modal.Submit!.Text);
        Assert.Equal("Close", modal.Close!.Text);
        Assert.Equal("callback", modal.CallbackId);
        Assert.Equal("metadata", modal.PrivateMetadata);
        Assert.True(modal.ClearOnClose);
        Assert.False(modal.NotifyOnClose);
        Assert.Equal("external", modal.ExternalId);
        Assert.True(modal.SubmitDisabled);
        Assert.Equal("modal", modal.Type);
    }

    [Fact]
    public void StringConstructor_WrapsText()
    {
        var modal = new ModalSurface("Title", [], "Submit", "Close", "callback");

        Assert.Equal("Title", modal.Title.Text);
        Assert.Equal("Submit", modal.Submit!.Text);
        Assert.Equal("Close", modal.Close!.Text);
        Assert.Equal("callback", modal.CallbackId);
    }

    [Fact]
    public void Serialize_WritesAllFields()
    {
        var json = ToJson(new ModalSurface("Title", [new SectionBlock("Text")], "Submit", "Close", "callback",
            "metadata", true, true, "external", true));

        AssertProperties(json, "type", "title", "blocks", "submit", "close", "callback_id", "private_metadata",
            "clear_on_close", "notify_on_close", "external_id", "submit_disabled");
        Assert.Equal("modal", json.GetProperty("type").GetString());
        Assert.Equal("Title", TextOf(json, "title"));
        Assert.Equal("plain_text", json.GetProperty("submit").GetProperty("type").GetString());
        Assert.Equal("section", json.GetProperty("blocks")[0].GetProperty("type").GetString());
    }

    [Fact]
    public void Serialize_OmitsNullFields()
    {
        AssertProperties(ToJson(new ModalSurface("Title", [])), "type", "title", "blocks");
    }

    [Fact]
    public void Title_ThrowsWhenNullOrTooLong()
    {
        Assert.Throws<ArgumentNullException>(() => new ModalSurface((PlainTextObject)null!, []));
        Assert.NotNull(new ModalSurface(Chars(24), []));
        Assert.Throws<ArgumentException>(() => new ModalSurface(Chars(25), []));
    }

    [Fact]
    public void Blocks_ThrowsWhenNullOrTooMany()
    {
        Assert.Throws<ArgumentNullException>(() => new ModalSurface("Title", null!));
        Assert.NotNull(new ModalSurface("Title",
            Enumerable.Range(0, 100).Select(_ => (IModalBlock)new DividerBlock()).ToList()));
        Assert.Throws<ArgumentException>(() =>
            new ModalSurface("Title", Enumerable.Range(0, 101).Select(_ => (IModalBlock)new DividerBlock()).ToList()));
    }

    [Fact]
    public void Buttons_ThrowWhenTooLong()
    {
        Assert.NotNull(new ModalSurface("Title", [], Chars(24), Chars(24)));
        Assert.Throws<ArgumentException>(() => new ModalSurface("Title", [], submit: Chars(25)));
        Assert.Throws<ArgumentException>(() => new ModalSurface("Title", [], close: Chars(25)));
    }

    [Fact]
    public void Identifiers_ThrowWhenTooLong()
    {
        Assert.NotNull(new ModalSurface("Title", [], callbackId: Chars(255), privateMetadata: Chars(3000)));
        Assert.Throws<ArgumentException>(() => new ModalSurface("Title", [], callbackId: Chars(256)));
        Assert.Throws<ArgumentException>(() => new ModalSurface("Title", [], privateMetadata: Chars(3001)));
    }

    [Fact]
    public void RoundTrip_PreservesValues()
    {
        var modal = RoundTrip(new ModalSurface("Title", [new HeaderBlock("Header")], "Submit", "Close", "callback",
            "metadata", true, false, "external", true));

        Assert.Equal("Title", modal.Title.Text);
        Assert.Equal("Header", Assert.IsType<HeaderBlock>(Assert.Single(modal.Blocks)).Text.Text);
        Assert.Equal("Submit", modal.Submit!.Text);
        Assert.Equal("Close", modal.Close!.Text);
        Assert.Equal("callback", modal.CallbackId);
        Assert.Equal("metadata", modal.PrivateMetadata);
        Assert.True(modal.ClearOnClose);
        Assert.False(modal.NotifyOnClose);
        Assert.Equal("external", modal.ExternalId);
        Assert.True(modal.SubmitDisabled);
    }

    [Fact]
    public void Deserialize_ReadsSlackPayloadWithTypeAfterOtherProperties()
    {
        const string json =
            """{"id":"V123","team_id":"T123","title":{"type":"plain_text","text":"Title"},"blocks":[{"type":"divider"}],"type":"modal","callback_id":"callback"}""";

        var modal = SlackSerializer.Deserialize<ModalSurface>(json)!;

        Assert.Equal("Title", modal.Title.Text);
        Assert.IsType<DividerBlock>(Assert.Single(modal.Blocks));
        Assert.Equal("callback", modal.CallbackId);
    }

    [Fact]
    public void TitleConstructor_StartsWithoutBlocks()
    {
        var modal = new ModalSurface("Feedback");

        Assert.Equal("Feedback", modal.Title.Text);
        Assert.Empty(modal.Blocks);
    }

    [Fact]
    public void FluentChain_SetsButtonsAndBlocks()
    {
        var modal = new ModalSurface("Feedback")
            .WithSubmit("Send")
            .WithClose("Cancel")
            .WithCallbackId("feedback")
            .WithNotifyOnClose()
            .Add(new InputBlock("Comments", new PlainTextInputElement("comments")), new DividerBlock());

        Assert.Equal(("Send", "Cancel", "feedback"), (modal.Submit!.Text, modal.Close!.Text, modal.CallbackId));
        Assert.True(modal.NotifyOnClose);
        Assert.Equal(2, modal.Blocks.Count);
    }

    [Fact]
    public void ToJson_MatchesSlackSerializer()
    {
        var modal = new ModalSurface("Feedback").Add(new DividerBlock());

        Assert.Equal(SlackSerializer.Serialize(modal, indented: true), modal.ToJson(indented: true));
    }

    [Fact]
    public void Constructor_ThrowsWhenInputBlockHasNoSubmit()
    {
        Assert.NotNull(new ModalSurface("Title", [Input("a")], "Submit"));
        var exception = Assert.Throws<ArgumentException>(() => new ModalSurface("Title", [Input("a")]));
        Assert.Equal("Blocks", exception.ParamName);
    }

    [Fact]
    public void Add_ThrowsWhenInputBlockIsAddedBeforeSubmit()
    {
        Assert.NotNull(new ModalSurface("Title").WithSubmit("Submit").Add(Input("a")));
        Assert.Throws<ArgumentException>(() => new ModalSurface("Title").Add(Input("a")));
    }

    [Fact]
    public void WithSubmit_ThrowsWhenRemovingSubmitFromModalWithInputBlock()
    {
        var modal = new ModalSurface("Title", [Input("a")], "Submit");

        var exception = Assert.Throws<ArgumentException>(() => modal.WithSubmit((PlainTextObject?)null));
        Assert.Equal("Submit", exception.ParamName);
    }

    [Fact]
    public void Deserialize_ReadsInputBlockWithSubmitAfterBlocks()
    {
        const string json =
            """{"type":"modal","title":{"type":"plain_text","text":"Title"},"blocks":[{"type":"input","label":{"type":"plain_text","text":"Label"},"element":{"type":"plain_text_input","action_id":"a"}}],"submit":{"type":"plain_text","text":"Submit"}}""";

        var modal = SlackSerializer.Deserialize<ModalSurface>(json)!;

        Assert.Equal("Submit", modal.Submit!.Text);
        Assert.IsType<InputBlock>(Assert.Single(modal.Blocks));
    }

    [Fact]
    public void Blocks_ThrowsWhenBlockIdsRepeat()
    {
        Assert.NotNull(new ModalSurface("Title", [new DividerBlock("a"), new DividerBlock("b")]));
        Assert.Throws<ArgumentException>(() =>
            new ModalSurface("Title", [new DividerBlock("a"), new DividerBlock("a")]));
    }

    [Fact]
    public void Blocks_ThrowsWhenMoreThanOneElementFocusesOnLoad()
    {
        Assert.NotNull(new ModalSurface("Title", [Input("a", focus: true), Input("b")], "Submit"));
        Assert.Throws<ArgumentException>(() =>
            new ModalSurface("Title", [Input("a", focus: true), Input("b", focus: true)], "Submit"));
    }

    [Fact]
    public void Blocks_CountsFocusOnLoadInSectionsAndActions()
    {
        var section = new SectionBlock("Pick a date")
            .WithAccessory(new DatePickerElement("date").WithFocusOnLoad());
        var actions = new ActionsBlock([new DatePickerElement("other_date").WithFocusOnLoad()]);

        Assert.Throws<ArgumentException>(() => new ModalSurface("Title", [section, actions]));
    }

    [Fact]
    public void Blocks_ThrowsWhenLayoutHoldsBlockModalsDontSupport()
    {
        Assert.NotNull(new ModalSurface("Title", [Layout(new DividerBlock(), new AlertBlock("Careful"))]));

        var table = new TableBlock([[new RawTextCell("a")]]);
        var exception = Assert.Throws<ArgumentException>(() => new ModalSurface("Title", [Layout(table)]));
        Assert.Equal("Blocks", exception.ParamName);
        Assert.Contains("table block inside a layout block", exception.Message);
    }

    [Fact]
    public void Blocks_ThrowsWhenLayoutFallbackHoldsBlockModalsDontSupport()
    {
        var table = new TableBlock([[new RawTextCell("a")]]);

        Assert.NotNull(new ModalSurface("Title", [Layout(new DividerBlock()).WithFallback(new DividerBlock())]));
        Assert.Throws<ArgumentException>(() =>
            new ModalSurface("Title", [Layout(new DividerBlock()).WithFallback(table)]));
    }

    [Fact]
    public void Blocks_ThrowsWhenInputBlockInsideLayoutHasNoSubmit()
    {
        Assert.NotNull(new ModalSurface("Title", [Layout(Input("a"))], "Submit"));
        Assert.Throws<ArgumentException>(() => new ModalSurface("Title", [Layout(Input("a"))]));
    }

    [Fact]
    public void WithSubmit_ThrowsWhenRemovingSubmitFromModalWithInputBlockInsideLayout()
    {
        var modal = new ModalSurface("Title", [Layout(Input("a"))], "Submit");

        Assert.Throws<ArgumentException>(() => modal.WithSubmit((PlainTextObject?)null));
    }

    [Fact]
    public void Blocks_CountsFocusOnLoadInsideLayouts()
    {
        Assert.Throws<ArgumentException>(() =>
            new ModalSurface("Title", [Input("a", focus: true), Layout(Input("b", focus: true))], "Submit"));
    }

    private static InputBlock Input(string actionId, bool focus = false) =>
        new("Label", new PlainTextInputElement(actionId).WithFocusOnLoad(focus ? true : null));

    private static LayoutBlock Layout(params ILayoutChildBlock[] blocks) =>
        new("Label", [new LayoutRow(blocks.Select(block => new LayoutItem(block)).ToList())]);

    [Fact]
    public void WithMethods_SetEveryProperty()
    {
        var title = new PlainTextObject("Title");
        var block = new DividerBlock();

        var surface = new ModalSurface("Old")
            .WithTitle(title)
            .WithBlocks(block, null)
            .WithPrivateMetadata("metadata")
            .WithClearOnClose()
            .WithExternalId("external")
            .WithSubmitDisabled();

        Assert.Same(title, surface.Title);
        Assert.Same(block, Assert.Single(surface.Blocks));
        Assert.Equal("metadata", surface.PrivateMetadata);
        Assert.True(surface.ClearOnClose);
        Assert.Equal("external", surface.ExternalId);
        Assert.True(surface.SubmitDisabled);
    }

    [Fact]
    public void WithBlocks_Enumerable_SkipsNulls()
    {
        var block = new DividerBlock();

        var surface = new ModalSurface("Title").WithBlocks(new List<IModalBlock?> { block, null });

        Assert.Same(block, Assert.Single(surface.Blocks));
    }
}