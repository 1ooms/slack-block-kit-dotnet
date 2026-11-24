using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements.RichText;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a canvas element that renders as a link to a Slack canvas.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/canvas-element">Slack Canvas Element Documentation</seealso>
public record CanvasElement : Element, IRichTextSubElement
{
    public CanvasElement(
        string fileId,
        string? label = null,
        bool? hideTitle = null,
        string? sectionId = null,
        string? text = null,
        string? url = null,
        bool? isSkillInvocation = null,
        RichTextStyle? style = null)
    {
        FileId = fileId;
        Label = label;
        HideTitle = hideTitle;
        SectionId = sectionId;
        Text = text;
        Url = url;
        IsSkillInvocation = isSkillInvocation;
        Style = style;
    }

    [JsonPropertyName("file_id")]
    public string FileId
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    [JsonPropertyName("label")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Label { get; init; }

    [JsonPropertyName("hide_title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? HideTitle { get; init; }

    [JsonPropertyName("section_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SectionId
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    [JsonPropertyName("is_skill_invocation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsSkillInvocation { get; init; }

    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextStyle? Style { get; init; }

    public override string Type => "canvas";
}