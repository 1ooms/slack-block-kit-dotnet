namespace SlackBlockKit.Tests.Models.Surfaces;

public class MessageSurfaceTests
{
    [Fact]
    public void Constructor_SetsProperties()
    {
        List<IMessageBlock> blocks = [new HeaderBlock("Header")];

        var message = new MessageSurface("Text", blocks, "123.456", true);

        Assert.Equal("Text", message.Text);
        Assert.Equal(blocks, message.Blocks);
        Assert.Equal("123.456", message.ThreadTs);
        Assert.True(message.Mrkdwn);
    }

    [Fact]
    public void ParamsConstructor_SetsBlocks()
    {
        var message = new MessageSurface(new HeaderBlock("Header"), new DividerBlock());

        Assert.Null(message.Text);
        Assert.Equal(2, message.Blocks!.Count);
    }

    [Fact]
    public void Serialize_WritesAllFields()
    {
        var json = ToJson(new MessageSurface("Hello", [new HeaderBlock("Header"), new SectionBlock("Text")],
            "123.456", false));

        AssertProperties(json, "text", "blocks", "thread_ts", "mrkdwn");
        Assert.Equal("Hello", json.GetProperty("text").GetString());
        Assert.Equal("header", json.GetProperty("blocks")[0].GetProperty("type").GetString());
        Assert.Equal("section", json.GetProperty("blocks")[1].GetProperty("type").GetString());
    }

    [Fact]
    public void Serialize_OmitsNullFieldsAndType()
    {
        AssertProperties(ToJson(new MessageSurface("Hello")), "text");
    }

    [Fact]
    public void Blocks_ThrowsWhenTooMany()
    {
        Assert.NotNull(new MessageSurface(blocks: (List<IMessageBlock>?)null));
        Assert.NotNull(
            new MessageSurface(blocks: Enumerable.Range(0, 50).Select(_ => (IMessageBlock)new DividerBlock())
                .ToList()));
        Assert.Throws<ArgumentException>(() =>
            new MessageSurface(blocks: Enumerable.Range(0, 51).Select(_ => (IMessageBlock)new DividerBlock())
                .ToList()));
    }

    [Fact]
    public void RoundTrip_PreservesValues()
    {
        var message = RoundTrip(new MessageSurface("Text", [new HeaderBlock("Header")], "123.456", true));

        Assert.Equal("Text", message.Text);
        Assert.Equal("Header", Assert.IsType<HeaderBlock>(Assert.Single(message.Blocks!)).Text.Text);
        Assert.Equal("123.456", message.ThreadTs);
        Assert.True(message.Mrkdwn);
    }

    [Fact]
    public void Add_AppendsBlockToMessageWithoutBlocks()
    {
        var original = new MessageSurface(text: "Text");

        var changed = original.Add(new DividerBlock());

        Assert.Null(original.Blocks);
        Assert.IsType<DividerBlock>(Assert.Single(changed.Blocks!));
        Assert.Equal("Text", changed.Text);
    }

    [Fact]
    public void Add_ThrowsWhenExceeding50Blocks()
    {
        var message = new MessageSurface(blocks: Enumerable.Range(0, 50).Select(_ => (IMessageBlock)new DividerBlock())
            .ToList());

        Assert.Throws<ArgumentException>(() => message.Add(new DividerBlock()));
    }

    [Fact]
    public void FluentChain_SerializesLikeConstructor()
    {
        var fluent = new MessageSurface(new HeaderBlock("Deploy"))
            .Add(new ActionsBlock(new ButtonElement("Approve", "approve").Primary()))
            .Add(new ActionsBlock(new ButtonElement("Logs", "logs").WithUrl("https://example.com/logs"))
                .WithBlockId("links"));
        var constructed = new MessageSurface(null, [
            new HeaderBlock("Deploy"),
            new ActionsBlock([new ButtonElement("Approve", "approve", style: ButtonStyle.Primary)]),
            new ActionsBlock([new ButtonElement(new PlainTextObject("Logs"), "logs", url: "https://example.com/logs")],
                "links")
        ]);

        Assert.Equal(SlackSerializer.Serialize(constructed), SlackSerializer.Serialize(fluent));
    }

    [Fact]
    public void FluentChain_SetsMessageSettings()
    {
        var message = new MessageSurface().WithText("Fallback").WithThreadTs("123.456").WithMrkdwn()
            .Add(new DividerBlock());

        Assert.Equal(("Fallback", "123.456"), (message.Text, message.ThreadTs));
        Assert.True(message.Mrkdwn);
        Assert.Single(message.Blocks!);
    }

    [Fact]
    public void ToJson_MatchesSlackSerializer()
    {
        var message = new MessageSurface().WithText("Fallback").Add(new DividerBlock());

        Assert.Equal(SlackSerializer.Serialize(message, indented: true), message.ToJson(indented: true));
    }

    [Fact]
    public void WithBlocksAndAdd_SkipNulls()
    {
        var message = new MessageSurface().WithBlocks(new HeaderBlock("A"), null).Add(null, new DividerBlock());

        Assert.Equal(2, message.Blocks!.Count);
    }
}