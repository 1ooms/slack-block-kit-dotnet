namespace SlackBlockKit.Tests.Models.Blocks;

public class ActionsBlockTests
{
    [Fact]
    public void ListConstructor_SetsProperties()
    {
        var elements = new List<IActionsElement> { new ButtonElement("Click") };

        var block = new ActionsBlock(elements, "actions_1");

        Assert.Equal(elements, block.Elements);
        Assert.Equal("actions_1", block.BlockId);
        Assert.Equal("actions", block.Type);
    }

    [Fact]
    public void ParamsConstructor_CollectsElements()
    {
        var block = new ActionsBlock(new ButtonElement("A"), new DatePickerElement());

        Assert.Equal(2, block.Elements.Count);
        Assert.Null(block.BlockId);
    }

    [Fact]
    public void ParamsConstructor_ThrowsWhenEmpty()
    {
        Assert.Throws<ArgumentException>(() => new ActionsBlock());
    }

    [Fact]
    public void Serialize_WritesElementsWithDiscriminators()
    {
        var json = ToJson(new ActionsBlock([
            new ButtonElement("A"), new StaticSelect(options: [Option()]), new CheckboxesElement([TextOption()]),
            new OverflowMenuElement([OverflowOption()]), new WorkflowButtonElement("Run", "a", "https://slack.com/x")
        ], "actions_1"));

        AssertProperties(json, "type", "block_id", "elements");
        Assert.Equal("actions", json.GetProperty("type").GetString());
        Assert.Equal(["button", "static_select", "checkboxes", "overflow", "workflow_button"],
            json.GetProperty("elements").EnumerateArray().Select(e => e.GetProperty("type").GetString()));
    }

    [Fact]
    public void Serialize_OmitsBlockIdWhenNull()
    {
        AssertProperties(ToJson(new ActionsBlock(new ButtonElement("A"))), "type", "elements");
    }

    [Fact]
    public void Elements_ThrowsWhenNullOrEmpty()
    {
        Assert.Throws<ArgumentNullException>(() => new ActionsBlock((List<IActionsElement>)null!));
        Assert.Throws<ArgumentException>(() => new ActionsBlock(new List<IActionsElement>()));
    }

    [Fact]
    public void Elements_AllowsUpTo25()
    {
        var elements = Enumerable.Range(0, 25).Select(_ => (IActionsElement)new ButtonElement("A")).ToList();

        Assert.Equal(25, new ActionsBlock(elements).Elements.Count);

        elements.Add(new ButtonElement("A"));
        Assert.Throws<ArgumentException>(() => new ActionsBlock(elements));
    }

    [Fact]
    public void Elements_ThrowsWhenActionIdsRepeat()
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            new ActionsBlock(new ButtonElement("A", "same"), new DatePickerElement("same")));

        Assert.Equal("Elements", exception.ParamName);
    }

    [Fact]
    public void Elements_AllowsUniqueOrMissingActionIds()
    {
        var block = new ActionsBlock(new ButtonElement("A", "a"), new ButtonElement("B", "b"), new ButtonElement("C"),
            new ButtonElement("D"));

        Assert.Equal(4, block.Elements.Count);
    }

    [Fact]
    public void Add_ThrowsWhenActionIdRepeats()
    {
        var block = new ActionsBlock(new ButtonElement("A", "same"));

        Assert.Throws<ArgumentException>(() => block.Add(new ButtonElement("B", "same")));
    }

    [Fact]
    public void RoundTrip_PreservesValues()
    {
        var block = RoundTrip(new ActionsBlock([new ButtonElement("Go", "go")], "actions_1"));

        var button = Assert.IsType<ButtonElement>(Assert.Single(block.Elements));
        Assert.Equal("go", button.ActionId);
        Assert.Equal("actions_1", block.BlockId);
    }

    [Fact]
    public void Add_AppendsElementAndLeavesOriginalUnchanged()
    {
        var original = new ActionsBlock(new ButtonElement("A"));

        var changed = original.Add(new DatePickerElement());

        Assert.Single(original.Elements);
        Assert.Equal(2, changed.Elements.Count);
        Assert.IsType<DatePickerElement>(changed.Elements[1]);
    }

    [Fact]
    public void Add_ThrowsWhenExceeding25Elements()
    {
        var block = new ActionsBlock(Enumerable.Range(0, 25).Select(IActionsElement (i) => new ButtonElement($"{i}"))
            .ToList());

        Assert.Throws<ArgumentException>(() => block.Add(new ButtonElement("26")));
    }

    [Fact]
    public void Add_ElementsListCannotBeMutatedThroughCast()
    {
        var block = new ActionsBlock(new ButtonElement("A")).Add(new ButtonElement("B"));

        Assert.ThrowsAny<NotSupportedException>(() =>
            ((ICollection<IActionsElement>)block.Elements).Add(new ButtonElement("C")));
    }

    [Fact]
    public void FluentChain_SerializesLikeConstructor()
    {
        var fluent = new ActionsBlock(new ButtonElement("Approve", "approve").Primary())
            .Add(new ButtonElement("Roll back", "rollback").Danger())
            .WithBlockId("deploy_actions");
        var constructed = new ActionsBlock([
            new ButtonElement("Approve", "approve", style: ButtonStyle.Primary),
            new ButtonElement("Roll back", "rollback", style: ButtonStyle.Danger)
        ], "deploy_actions");

        Assert.Equal(SlackSerializer.Serialize(constructed), SlackSerializer.Serialize(fluent));
    }

    [Fact]
    public void Add_AppendsElementsAndSkipsNulls()
    {
        var block = new ActionsBlock(new ButtonElement("A", "a"))
            .Add(new ButtonElement("B", "b"), null, new ButtonElement("C", "c"));

        Assert.Equal(["a", "b", "c"], block.Elements.Cast<ActionElement>().Select(e => e.ActionId));
    }

    [Fact]
    public void WithElements_Params_ReplacesElementsAndSkipsNulls()
    {
        var block = new ActionsBlock(new ButtonElement("A", "a")).WithElements(null, new ButtonElement("B", "b"));

        Assert.Equal("b", Assert.IsType<ButtonElement>(Assert.Single(block.Elements)).ActionId);
    }

    [Fact]
    public void WithElements_OnlyNulls_Throws()
    {
        var block = new ActionsBlock(new ButtonElement("A", "a"));

        Assert.Throws<ArgumentException>(() => block.WithElements((IActionsElement?)null));
    }
}