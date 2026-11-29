namespace SlackBlockKit.Tests.Models.CompositionObjects;

public class DispatchActionConfigurationObjectTests
{
    [Fact]
    public void Serialize_WritesTriggerActionsAsSnakeCase()
    {
        var json = ToJson(new DispatchActionConfigurationObject(
            [TriggerActions.OnEnterPressed, TriggerActions.OnCharacterEntered]));

        AssertProperties(json, "trigger_actions_on");
        Assert.Equal(["on_enter_pressed", "on_character_entered"],
            json.GetProperty("trigger_actions_on").EnumerateArray().Select(e => e.GetString()));
    }

    [Fact]
    public void TriggerActionsOn_ThrowsWhenNull()
    {
        Assert.Throws<ArgumentNullException>(() => new DispatchActionConfigurationObject(null!));
    }

    [Fact]
    public void TriggerActionsOn_ThrowsWhenEmpty()
    {
        Assert.Throws<ArgumentException>(() => new DispatchActionConfigurationObject([]));
    }

    [Fact]
    public void WithTriggerActionsOn_Params_ReplacesTriggers()
    {
        var config = new DispatchActionConfigurationObject([TriggerActions.OnEnterPressed])
            .WithTriggerActionsOn(TriggerActions.OnCharacterEntered);

        Assert.Equal([TriggerActions.OnCharacterEntered], config.TriggerActionsOn);
    }

    [Fact]
    public void WithTriggerActionsOn_Enumerable_ReplacesTriggers()
    {
        var config = new DispatchActionConfigurationObject([TriggerActions.OnEnterPressed])
            .WithTriggerActionsOn(new List<TriggerActions> { TriggerActions.OnCharacterEntered });

        Assert.Equal([TriggerActions.OnCharacterEntered], config.TriggerActionsOn);
    }
}