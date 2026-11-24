using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a workflow button element that allows users to run a link trigger with customizable inputs.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/workflow-button-element">Slack Workflow Button Element Documentation</seealso>
public record WorkflowButtonElement : ActionElement, IActionsElement, ISectionElement
{
    private const int MaxTextLength = 75;
    private const int MaxAccessibilityLabelLength = 75;

    [JsonConstructor]
    public WorkflowButtonElement(
        PlainTextObject text,
        WorkflowObject workflow,
        string actionId,
        ButtonStyle? style = null,
        string? accessibilityLabel = null)
    {
        Text = text;
        Workflow = workflow;
        ActionId = actionId;
        Style = style;
        AccessibilityLabel = accessibilityLabel;
    }

    public WorkflowButtonElement(
        string text,
        string actionId,
        string triggerUrl,
        ButtonStyle? style = null)
        : this(new PlainTextObject(text), new WorkflowObject(triggerUrl), actionId, style)
    {
    }

    public override string Type => "workflow_button";

    [JsonPropertyName("text")]
    public PlainTextObject Text
    {
        get;
        init => field = ThrowIfNullOrExceedsLength(value, MaxTextLength);
    }

    public WorkflowButtonElement WithText(PlainTextObject text) => this with { Text = text };

    [JsonPropertyName("workflow")]
    public WorkflowObject Workflow
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public WorkflowButtonElement WithWorkflow(WorkflowObject workflow) => this with { Workflow = workflow };

    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ButtonStyle? Style { get; init; }

    public WorkflowButtonElement WithStyle(ButtonStyle? style) => this with { Style = style };

    [JsonPropertyName("accessibility_label")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AccessibilityLabel
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxAccessibilityLabelLength);
    }

    public WorkflowButtonElement WithAccessibilityLabel(string? accessibilityLabel)
    {
        return this with { AccessibilityLabel = accessibilityLabel };
    }
}