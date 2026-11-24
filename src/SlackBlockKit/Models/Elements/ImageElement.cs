using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents an image element that displays an image as part of a larger block of content.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/image-element">Slack Image Element Documentation</seealso>
public record ImageElement : Element, IContextElement, ISectionElement
{
    private const int MaxImageUrlLength = 3000;

    public ImageElement(string altText, string? imageUrl = null, SlackFileObject? slackFile = null)
    {
        ValidateAtLeastOne(imageUrl, slackFile);

        AltText = altText;
        ImageUrl = imageUrl;
        SlackFile = slackFile;
    }

    public override string Type => "image";

    [JsonPropertyName("alt_text")]
    public string AltText
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public ImageElement WithAltText(string altText) => this with { AltText = altText };

    [JsonPropertyName("image_url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ImageUrl
    {
        get;
        init => field = ThrowIfEmptyOrExceedsLength(value, MaxImageUrlLength);
    }

    public ImageElement WithImageUrl(string? imageUrl) => this with { ImageUrl = imageUrl };

    [JsonPropertyName("slack_file")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public SlackFileObject? SlackFile { get; init; }

    public ImageElement WithSlackFile(SlackFileObject? slackFile) => this with { SlackFile = slackFile };

    public static ImageElement FromImageUrl(string altText, string imageUrl)
    {
        return new ImageElement(altText: altText, imageUrl: imageUrl);
    }

    public static ImageElement FromSlackFile(string altText, SlackFileObject slackFile)
    {
        return new ImageElement(altText: altText, slackFile: slackFile);
    }

    private static void ValidateAtLeastOne(string? imageUrl, SlackFileObject? slackFile)
    {
        // The Slack API accepts a whitespace image_url for image elements.
        if (imageUrl == null && slackFile == null)
        {
            throw new ArgumentException("Either imageUrl or slackFile must be provided for ImageElement.");
        }
    }
}