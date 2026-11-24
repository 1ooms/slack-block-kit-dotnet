using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements.RichText;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a list record element that renders as a link to a Slack list record.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/list-record-element">Slack List Record Element Documentation</seealso>
public record ListRecordElement : Element, IRichTextSubElement
{
    public ListRecordElement(
        string fileId,
        string? recordId = null,
        string? viewId = null,
        string? text = null,
        string? url = null,
        RichTextStyle? style = null)
    {
        FileId = fileId;
        RecordId = recordId;
        ViewId = viewId;
        Text = text;
        Url = url;
        Style = style;
    }

    [JsonPropertyName("file_id")]
    public string FileId
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    public ListRecordElement WithFileId(string fileId) => this with { FileId = fileId };

    [JsonPropertyName("record_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RecordId
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    public ListRecordElement WithRecordId(string? recordId) => this with { RecordId = recordId };

    [JsonPropertyName("view_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ViewId
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    public ListRecordElement WithViewId(string? viewId) => this with { ViewId = viewId };

    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    public ListRecordElement WithText(string? text) => this with { Text = text };

    [JsonPropertyName("url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Url
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    public ListRecordElement WithUrl(string? url) => this with { Url = url };

    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextStyle? Style { get; init; }

    public ListRecordElement WithStyle(RichTextStyle? style) => this with { Style = style };

    public override string Type => "list_record";
}