using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements.RichText;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a workflow mention element that renders as a link to a workflow.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/workflow-mention-element">Slack Workflow Mention Element Documentation</seealso>
public record WorkflowMentionElement : Element, IRichTextSubElement
{
    public WorkflowMentionElement(
        string workflowId,
        string functionTriggerId,
        string text,
        string? url = null,
        string? channelId = null,
        string? ts = null,
        RichTextStyle? style = null)
    {
        WorkflowId = workflowId;
        FunctionTriggerId = functionTriggerId;
        Text = text;
        Url = url;
        ChannelId = channelId;
        Ts = ts;
        Style = style;
    }

    [JsonPropertyName("workflow_id")]
    public string WorkflowId
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    public WorkflowMentionElement WithWorkflowId(string workflowId) => this with { WorkflowId = workflowId };

    [JsonPropertyName("function_trigger_id")]
    public string FunctionTriggerId
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    public WorkflowMentionElement WithFunctionTriggerId(string functionTriggerId)
    {
        return this with { FunctionTriggerId = functionTriggerId };
    }

    [JsonPropertyName("text")]
    public string Text
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    public WorkflowMentionElement WithText(string text) => this with { Text = text };

    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    public WorkflowMentionElement WithUrl(string? url) => this with { Url = url };

    [JsonPropertyName("channel_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ChannelId
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    public WorkflowMentionElement WithChannelId(string? channelId) => this with { ChannelId = channelId };

    [JsonPropertyName("ts")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Ts
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    public WorkflowMentionElement WithTs(string? ts) => this with { Ts = ts };

    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextStyle? Style { get; init; }

    public WorkflowMentionElement WithStyle(RichTextStyle? style) => this with { Style = style };

    public override string Type => "workflow_mention";
}