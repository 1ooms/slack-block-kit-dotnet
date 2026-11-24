using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements.RichText;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a usergroup element that renders as a mention of a Slack user group.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/usergroup-element">Slack Usergroup Element Documentation</seealso>
public record UsergroupElement : Element, IRichTextSubElement
{
    public UsergroupElement(
        string usergroupId,
        RichTextStyle? style = null)
    {
        UsergroupId = usergroupId;
        Style = style;
    }

    [JsonPropertyName("usergroup_id")]
    public string UsergroupId
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    public UsergroupElement WithUsergroupId(string usergroupId) => this with { UsergroupId = usergroupId };

    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextStyle? Style { get; init; }

    public UsergroupElement WithStyle(RichTextStyle? style) => this with { Style = style };

    public override string Type => "usergroup";
}