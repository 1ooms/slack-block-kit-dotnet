using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using SlackBlockKit.Models.Elements.RichText;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents an emoji element that displays an emoji.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/emoji-element">Slack Emoji Element Documentation</seealso>
public partial record EmojiElement : Element, IRichTextSubElement
{
    public EmojiElement(string name, string? unicode = null)
    {
        Name = name;
        Unicode = unicode;
    }

    [JsonPropertyName("name")]
    public string Name
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    public EmojiElement WithName(string name) => this with { Name = name };

    [JsonPropertyName("unicode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Unicode
    {
        get;
        init
        {
            if (value != null && !UnicodeRegex().IsMatch(value))
                throw new ArgumentException(
                    $"Invalid Unicode '{value}'. Unicode must match regex pattern '^[0-9a-f-]+$'.",
                    nameof(value));
            field = value;
        }
    }

    public EmojiElement WithUnicode(string? unicode) => this with { Unicode = unicode };

    public override string Type => "emoji";

    [GeneratedRegex("^[0-9a-f-]+$")]
    private static partial Regex UnicodeRegex();
}