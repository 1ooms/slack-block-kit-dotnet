using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements.RichText;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a file element that renders as a link to a Slack file.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/file-element">Slack File Element Documentation</seealso>
public record FileElement : Element, IRichTextSubElement
{
    public FileElement(
        string fileId,
        string? text = null,
        string? url = null,
        bool? isSkillInvocation = null,
        RichTextStyle? style = null)
    {
        FileId = fileId;
        Text = text;
        Url = url;
        IsSkillInvocation = isSkillInvocation;
        Style = style;
    }

    [JsonPropertyName("file_id")]
    public string FileId
    {
        get;
        init => field = ThrowIfNull(value);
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

    public override string Type => "file";
}