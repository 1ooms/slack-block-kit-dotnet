using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.CompositionObjects.TextObjects;

/// <summary>
/// Represents a markdown text object in Slack Block Kit (<c>type: "mrkdwn"</c>).
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/composition-objects/text-object">Slack mrkdwn Object Documentation</seealso>
public record MarkdownTextObject : TextObject
{
    public MarkdownTextObject(string text, bool? verbatim = null) : base(text)
    {
        Verbatim = verbatim;
    }

    public override string Type => "mrkdwn";

    /// <summary>
    /// When <c>true</c>, Slack doesn't turn URLs, channel names and user mentions into links. Defaults to <c>false</c>.
    /// </summary>
    [JsonPropertyName("verbatim")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Verbatim { get; init; }

    public MarkdownTextObject WithVerbatim(bool? verbatim = true) => this with { Verbatim = verbatim };

    public static implicit operator MarkdownTextObject(string text)
    {
        return new MarkdownTextObject(text);
    }
}