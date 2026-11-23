using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.CompositionObjects.TextObjects;

/// <summary>
/// Represents a plain text object in Slack Block Kit (<c>type: "plain_text"</c>).
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/composition-objects/text-object">Slack plain_text Object Documentation</seealso>
public class PlainTextObject(string text, bool? emoji = null) : TextObject(text)
{
    public override string Type => "plain_text";

    [JsonPropertyName("emoji")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Emoji { get; init; } = emoji;

    public static implicit operator PlainTextObject(string text)
    {
        return new PlainTextObject(text);
    }
}