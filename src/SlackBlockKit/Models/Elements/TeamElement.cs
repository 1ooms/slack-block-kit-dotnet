using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements.RichText;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a team element that renders as a mention of a workspace or team.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/team-element">Slack Team Element Documentation</seealso>
public record TeamElement : Element, IRichTextSubElement
{
    public TeamElement(
        string teamId,
        RichTextStyle? style = null)
    {
        TeamId = teamId;
        Style = style;
    }

    [JsonPropertyName("team_id")]
    public string TeamId
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public TeamElement WithTeamId(string teamId) => this with { TeamId = teamId };

    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextStyle? Style { get; init; }

    public TeamElement WithStyle(RichTextStyle? style) => this with { Style = style };

    public override string Type => "team";
}