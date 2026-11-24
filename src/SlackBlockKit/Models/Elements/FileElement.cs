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

    public FileElement WithFileId(string fileId) => this with { FileId = fileId };

    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    public FileElement WithText(string? text) => this with { Text = text };

    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    public FileElement WithUrl(string? url) => this with { Url = url };

    [JsonPropertyName("is_skill_invocation")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? IsSkillInvocation { get; init; }

    public FileElement WithIsSkillInvocation(bool? isSkillInvocation = true)
    {
        return this with { IsSkillInvocation = isSkillInvocation };
    }

    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextStyle? Style { get; init; }

    public FileElement WithStyle(RichTextStyle? style) => this with { Style = style };

    public override string Type => "file";
}