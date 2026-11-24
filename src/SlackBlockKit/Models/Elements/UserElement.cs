using System.Text.Json.Serialization;
using SlackBlockKit.Models.Elements.RichText;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a user element that renders as a mention of a Slack user.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/user-element">Slack User Element Documentation</seealso>
public record UserElement : Element, IRichTextSubElement
{
    public UserElement(
        string userId,
        RichTextStyle? style = null,
        bool? fromLlm = null)
    {
        UserId = userId;
        Style = style;
        FromLlm = fromLlm;
    }

    [JsonPropertyName("user_id")]
    public string UserId
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    public UserElement WithUserId(string userId) => this with { UserId = userId };

    [JsonPropertyName("style")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RichTextStyle? Style { get; init; }

    public UserElement WithStyle(RichTextStyle? style) => this with { Style = style };

    [JsonPropertyName("from_llm")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FromLlm { get; init; }

    public UserElement WithFromLlm(bool? fromLlm = true) => this with { FromLlm = fromLlm };

    public override string Type => "user";
}