using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.CompositionObjects;

/// <summary>
/// Specifies the trigger actions for a Dispatch Action.
/// </summary>
public enum TriggerActions
{
    OnEnterPressed,
    OnCharacterEntered
}

/// <summary>
/// Determines when a plain text input element returns its value to your app backend.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/composition-objects/dispatch-action-configuration-object">Slack Dispatch Action Configuration Documentation</seealso>
public record DispatchActionConfigurationObject : CompositionObject
{
    public DispatchActionConfigurationObject(IReadOnlyList<TriggerActions> triggerActionsOn)
    {
        TriggerActionsOn = triggerActionsOn;
    }

    [JsonPropertyName("trigger_actions_on")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<TriggerActions> TriggerActionsOn
    {
        get;
        init => field = ThrowIfNullOrEmpty(Freeze(value));
    }

    public DispatchActionConfigurationObject WithTriggerActionsOn(IEnumerable<TriggerActions> triggerActionsOn)
    {
        return this with { TriggerActionsOn = triggerActionsOn.ToList() };
    }

    public DispatchActionConfigurationObject WithTriggerActionsOn(params TriggerActions[] triggerActionsOn)
    {
        return WithTriggerActionsOn((IEnumerable<TriggerActions>)triggerActionsOn);
    }
}