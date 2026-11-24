using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements.RichText;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a work object mention element that renders as a Work Object reference.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/work-object-mention-element">Slack Work Object Mention Element Documentation</seealso>
public record WorkObjectMentionElement : Element, IRichTextSubElement
{
    public WorkObjectMentionElement(
        string entityId,
        string appId,
        string text,
        string url,
        string? iconUrl = null,
        bool? fullSizePreviewEnabled = null,
        string? productName = null,
        RichTextStyle? style = null)
    {
        EntityId = entityId;
        AppId = appId;
        Text = text;
        Url = url;
        IconUrl = iconUrl;
        FullSizePreviewEnabled = fullSizePreviewEnabled;
        ProductName = productName;
        Style = style;
    }

    [JsonPropertyName("entity_id")]
    public string EntityId
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    public WorkObjectMentionElement WithEntityId(string entityId) => this with { EntityId = entityId };

    [JsonPropertyName("app_id")]
    public string AppId
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    public WorkObjectMentionElement WithAppId(string appId) => this with { AppId = appId };

    [JsonPropertyName("text")]
    public string Text
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    public WorkObjectMentionElement WithText(string text) => this with { Text = text };

    [JsonPropertyName("url")]
    public string Url
    {
        get;
        init
        {
            ThrowIfNull(value);
            field = ThrowIfNotValidUrl(value)!;
        }
    }

    public WorkObjectMentionElement WithUrl(string url) => this with { Url = url };

    [JsonPropertyName("icon_url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? IconUrl
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    public WorkObjectMentionElement WithIconUrl(string? iconUrl) => this with { IconUrl = iconUrl };

    [JsonPropertyName("full_size_preview_enabled")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FullSizePreviewEnabled { get; init; }

    public WorkObjectMentionElement WithFullSizePreviewEnabled(bool? fullSizePreviewEnabled = true)
    {
        return this with { FullSizePreviewEnabled = fullSizePreviewEnabled };
    }

    [JsonPropertyName("product_name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ProductName
    {
        get;
        init => field = ThrowIfEmpty(value);
    }

    public WorkObjectMentionElement WithProductName(string? productName) => this with { ProductName = productName };

    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextStyle? Style { get; init; }

    public WorkObjectMentionElement WithStyle(RichTextStyle? style) => this with { Style = style };

    public override string Type => "work_object_mention";
}