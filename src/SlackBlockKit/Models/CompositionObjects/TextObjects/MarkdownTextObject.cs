using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.CompositionObjects.TextObjects;

/// <summary>
/// Represents a markdown text object in Slack Block Kit (<c>type: "mrkdwn"</c>).
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/composition-objects/text-object">Slack mrkdwn Object Documentation</seealso>
public class MarkdownTextObject(string text, bool? verbatim = null) : TextObject(text)
{
    public override string Type => "mrkdwn";

    [JsonPropertyName("verbatim")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Verbatim { get; init; } = verbatim;

    public static implicit operator MarkdownTextObject(string text)
    {
        return new MarkdownTextObject(text);
    }
}