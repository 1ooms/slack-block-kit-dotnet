using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.CompositionObjects;

/// <summary>
/// Defines an object containing workflow information for a workflow button.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/composition-objects/workflow-object">Slack Workflow Object Documentation</seealso>
public record WorkflowObject : CompositionObject
{
    [JsonConstructor]
    public WorkflowObject(TriggerObject trigger)
    {
        Trigger = trigger;
    }

    public WorkflowObject(string triggerUrl, IReadOnlyList<CustomizableInputParameter>? parameters = null)
        : this(new TriggerObject(triggerUrl, parameters))
    {
    }

    public WorkflowObject(string triggerUrl, Dictionary<string, string> parameters)
        : this(new TriggerObject(triggerUrl, parameters))
    {
    }

    [JsonPropertyName("trigger")]
    public TriggerObject Trigger
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public WorkflowObject WithTrigger(TriggerObject trigger) => this with { Trigger = trigger };
}