using static SlackBlockKit.Blocks;
using static SlackBlockKit.CompositionObjects;
using static SlackBlockKit.Elements;
using static SlackBlockKit.Surfaces;

namespace SlackBlockKit.Tests;

public class SurfacesTests
{
    [Fact]
    public void Message_CollectsBlocksAndSkipsNulls()
    {
        const bool hasAlert = false;

        var message = Message(Header("System Status"), hasAlert ? Section("*Degraded*") : null, Divider());

        Assert.Equal(["header", "divider"], message.Blocks!.Cast<Block>().Select(b => b.Type));
        Assert.Null(message.Text);
    }

    [Fact]
    public void Message_WithText_SetsText()
    {
        var message = Message("Fallback", Section("Hello"));

        Assert.Equal("Fallback", message.Text);
        Assert.Single(message.Blocks!);
    }

    [Fact]
    public void Message_WithoutBlocks_LeavesOutBlocks()
    {
        AssertNoProperty(ToJson(Message("Just text")), "blocks");
        Assert.Null(Message().Blocks);
    }

    [Fact]
    public void Modal_SetsTitleAndBlocks()
    {
        var modal = Modal("Feedback", Section("Tell us more"), null);

        Assert.Equal("Feedback", modal.Title.Text);
        Assert.Single(modal.Blocks);
    }

    [Fact]
    public void Modal_WithSubmit_AllowsInputBlocks()
    {
        var modal = Modal("Feedback", "Send", Input("Comments", PlainTextInput("comments")), null);

        Assert.Equal("Send", modal.Submit!.Text);
        Assert.IsType<InputBlock>(Assert.Single(modal.Blocks));
    }

    [Fact]
    public void Home_CollectsBlocks()
    {
        var home = Home(Header("Welcome"), Alert("Maintenance tonight", AlertLevel.Warning));

        Assert.Equal(2, home.Blocks.Count);
    }

    [Fact]
    public void PlanExample1_ChainedModal_SerializesLikeConstructors()
    {
        var modal = Modal("Pizza Order", "Order",
                Section("Choose your crust and toppings:"),
                Input("Crust", StaticSelect("crust_select", "Select crust type",
                    PlainTextOption("Thin Crust", "thin"),
                    PlainTextOption("Deep Dish", "deep"),
                    PlainTextOption("Stuffed Crust", "stuffed"))),
                Input("Toppings", Checkboxes("toppings_select",
                    TextOption("Pepperoni", "pep"),
                    TextOption("Mushrooms", "mush"),
                    TextOption("Extra Cheese", "cheese"))),
                Divider(),
                Actions(
                    Button("Submit Order", "submit_pizza").Primary().WithValue("order_now"),
                    Button("Cancel", "cancel_pizza").Danger()))
            .WithClose("Nevermind");

        var constructed = new ModalSurface("Pizza Order", [
            new SectionBlock("Choose your crust and toppings:"),
            new InputBlock("Crust", new StaticSelect("crust_select", [
                new PlainTextOptionObject("Thin Crust", "thin"),
                new PlainTextOptionObject("Deep Dish", "deep"),
                new PlainTextOptionObject("Stuffed Crust", "stuffed")
            ], placeholder: "Select crust type")),
            new InputBlock("Toppings", new CheckboxesElement([
                new TextOptionObject(new PlainTextObject("Pepperoni"), "pep"),
                new TextOptionObject(new PlainTextObject("Mushrooms"), "mush"),
                new TextOptionObject(new PlainTextObject("Extra Cheese"), "cheese")
            ], "toppings_select")),
            new DividerBlock(),
            new ActionsBlock([
                new ButtonElement("Submit Order", "submit_pizza", "order_now", ButtonStyle.Primary),
                new ButtonElement("Cancel", "cancel_pizza", style: ButtonStyle.Danger)
            ])
        ], submit: "Order", close: "Nevermind");

        Assert.Equal(SlackSerializer.Serialize(constructed), modal.ToJson());
    }

    [Theory]
    [InlineData(true, 6)]
    [InlineData(false, 5)]
    public void PlanExample2_UpfrontMessageWithInlineConditional_SkipsNullBlocks(bool isFailed, int blockCount)
    {
        // The plan used an alert block here, but Slack only allows alerts in modals and App Home tabs.
        var message = Message(
            Header("Deployment Report"),
            isFailed ? Section("*Deployment failed!* Rollback initiated.") : null,
            Section("*api-service* deployment details.")
                .WithFields(
                    "*Version*\nv2.4.1",
                    "*Duration*\n3m 12s")
                .WithAccessory(
                    Button("View logs", "view_logs").WithUrl("https://example.com/logs")),
            Divider(),
            Actions(
                Button("Approve", "approve_deploy").Primary().WithValue("deploy-123"),
                Button("Roll back", "rollback_deploy").Danger().WithValue("deploy-123")),
            Context(
                MarkdownText("Triggered by <@U012AB3CD>")));

        Assert.Equal(blockCount, message.Blocks!.Count);
        var details = message.Blocks.OfType<SectionBlock>().Last();
        Assert.Equal(["*Version*\nv2.4.1", "*Duration*\n3m 12s"], details.Fields!.Select(f => f.Text));
        Assert.IsType<ButtonElement>(details.Accessory);
    }

    [Fact]
    public void EverySurface_HasAFactoryMethod()
    {
        AssertEveryModelHasAFactoryMethod(typeof(Surfaces),
            type => type.Namespace == typeof(MessageSurface).Namespace);
    }
}