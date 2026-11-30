using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents a video block (<c>type: "video"</c>) that displays an embedded video player.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/video-block">Slack Video Block Documentation</seealso>
public record VideoBlock : Block, IMessageBlock, IModalBlock, IHomeBlock,
    IContainerChildBlock, ILayoutChildBlock, ILayoutFallbackBlock
{
    private const int MaxAuthorNameLength = 50;
    private const int MaxDescriptionLength = 200;
    private const int MaxTitleLength = 200;

    private static readonly string[] SlackDomains =
        ["slack.com", "slack-edge.com", "slack-files.com", "slack-imgs.com", "slackb.com", "slack-redir.net"];

    [JsonConstructor]
    public VideoBlock(
        string altText,
        PlainTextObject title,
        string thumbnailUrl,
        string videoUrl,
        string? titleUrl = null,
        string? providerName = null,
        string? authorName = null,
        PlainTextObject? description = null,
        string? providerIconUrl = null,
        string? blockId = null)
    {
        AltText = altText;
        Title = title;
        ThumbnailUrl = thumbnailUrl;
        VideoUrl = videoUrl;
        TitleUrl = titleUrl;
        ProviderName = providerName;
        AuthorName = authorName;
        Description = description;
        ProviderIconUrl = providerIconUrl;
        BlockId = blockId;
    }

    public VideoBlock(
        string altText,
        string title,
        string thumbnailUrl,
        string videoUrl,
        string? titleUrl = null,
        string? providerName = null,
        string? blockId = null)
        : this(
            altText,
            new PlainTextObject(title),
            thumbnailUrl,
            videoUrl,
            titleUrl,
            providerName,
            null,
            null,
            null,
            blockId)
    {
    }

    public override string Type => "video";

    [JsonPropertyName("alt_text")]
    public string AltText
    {
        get;
        init => field = ThrowIfNull(value);
    }

    [JsonPropertyName("author_name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AuthorName
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxAuthorNameLength);
    }

    [JsonPropertyName("description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PlainTextObject? Description
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxDescriptionLength);
    }

    /// <remarks>
    /// Deliberately not validated as a URL: the Slack API accepts an empty or whitespace-only value.
    /// </remarks>
    [JsonPropertyName("provider_icon_url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ProviderIconUrl { get; init; }

    [JsonPropertyName("provider_name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ProviderName { get; init; }

    [JsonPropertyName("title")]
    public PlainTextObject Title
    {
        get;
        init => field = ThrowIfNullOrExceedsLength(value, MaxTitleLength);
    }

    /// <remarks>
    /// Must be the non-embeddable page for the same video as VideoUrl.
    /// When set, it must be a valid <c>https</c> URL. <c>http</c> URLs,
    /// empty strings and whitespace are rejected by the Slack API.
    /// </remarks>
    [JsonPropertyName("title_url")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TitleUrl
    {
        get;
        init => field = ThrowIfNotValidHttpsUrl(value);
    }

    /// <remarks>
    /// Deliberately not validated as a URL. The Slack API accepts
    /// a whitespace-only value (but not an empty string).
    /// </remarks>
    [JsonPropertyName("thumbnail_url")]
    public string ThumbnailUrl
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    /// <remarks>
    /// <para>
    /// Must be an absolute <c>http</c> or <c>https</c> URL that doesn't point to a Slack domain.
    /// </para>
    /// <para>
    /// Slack also requires the following, which can't be checked here because they depend on your app's
    /// configuration or on the server hosting the video:
    /// - the URL's domain must be one of your app's unfurl domains,
    /// - the URL must be publicly accessible (or a unique URL only reachable via Slack)
    /// - it must be embeddable in an iFrame
    /// - it must return a 2xx status, or a 3xx followed by a 2xx within fewer than 5 redirects.
    /// </para>
    /// </remarks>
    /// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/video-block">Slack Video Block Documentation</seealso>
    [JsonPropertyName("video_url")]
    public string VideoUrl
    {
        get;
        init
        {
            ThrowIfNullOrEmpty(value);
            ThrowIfNotValidUrl(value);

            if (IsSlackDomain(new Uri(value).Host))
                throw new ArgumentException("VideoUrl must not point to a Slack domain.", nameof(VideoUrl));

            field = value;
        }
    }

    public VideoBlock WithAltText(string altText) => this with { AltText = altText };

    public VideoBlock WithAuthorName(string? authorName) => this with { AuthorName = authorName };

    public VideoBlock WithDescription(PlainTextObject? description) => this with { Description = description };

    public VideoBlock WithProviderIconUrl(string? providerIconUrl) => this with { ProviderIconUrl = providerIconUrl };

    public VideoBlock WithProviderName(string? providerName) => this with { ProviderName = providerName };

    public VideoBlock WithTitle(PlainTextObject title) => this with { Title = title };

    public VideoBlock WithTitleUrl(string? titleUrl) => this with { TitleUrl = titleUrl };

    public VideoBlock WithThumbnailUrl(string thumbnailUrl) => this with { ThumbnailUrl = thumbnailUrl };

    public VideoBlock WithVideoUrl(string videoUrl) => this with { VideoUrl = videoUrl };

    private static bool IsSlackDomain(string host)
    {
        return SlackDomains.Any(domain =>
            host.Equals(domain, StringComparison.OrdinalIgnoreCase)
            || host.EndsWith("." + domain, StringComparison.OrdinalIgnoreCase));
    }
}