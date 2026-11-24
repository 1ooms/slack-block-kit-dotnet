using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.CompositionObjects.TextObjects;
using SlackBlockKit.Models.Elements;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents a card block (<c>type: "card"</c>) that provides a structured, hierarchical layout for information with titles, images, and actions.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/card-block">Slack Card Block Documentation</seealso>
public record CardBlock : Block, IMessageBlock, IModalBlock, IHomeBlock
{
    private const int MaxTitleLength = 150;
    private const int MaxSubtitleLength = 150;
    private const int MaxBodyLength = 200;
    private const int MaxSubtextLength = 200;
    private const int MaxActions = 3;

    public CardBlock(
        TextObject? title = null,
        TextObject? subtitle = null,
        TextObject? body = null,
        TextObject? subtext = null,
        ImageElement? heroImage = null,
        ImageElement? icon = null,
        SlackIconObject? slackIcon = null,
        IReadOnlyList<ButtonElement>? actions = null,
        string? blockId = null)
    {
        ValidateRequiredContent(heroImage, title, actions, body);
        ValidateIcons(icon, slackIcon);

        if (title != null) Title = title;
        if (body != null) Body = body;
        if (heroImage != null) HeroImage = heroImage;
        if (actions != null) Actions = actions;
        if (icon != null) Icon = icon;
        if (slackIcon != null) SlackIcon = slackIcon;
        Subtitle = subtitle;
        Subtext = subtext;
        BlockId = blockId;
    }

    public override string Type => "card";

    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TextObject? Title
    {
        get;
        init
        {
            ThrowIfExceedsLength(value, MaxTitleLength);
            ValidateRequiredContent(HeroImage, value, Actions, Body);
            field = value;
        }
    }

    public CardBlock WithTitle(TextObject? title) => this with { Title = title };

    public CardBlock WithTitle(string markdownText) => WithTitle(new MarkdownTextObject(markdownText));

    [JsonPropertyName("subtitle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TextObject? Subtitle
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxSubtitleLength);
    }

    public CardBlock WithSubtitle(TextObject? subtitle) => this with { Subtitle = subtitle };

    public CardBlock WithSubtitle(string markdownText) => WithSubtitle(new MarkdownTextObject(markdownText));

    [JsonPropertyName("body")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TextObject? Body
    {
        get;
        init
        {
            ThrowIfExceedsLength(value, MaxBodyLength);
            ValidateRequiredContent(HeroImage, Title, Actions, value);
            field = value;
        }
    }

    public CardBlock WithBody(TextObject? body) => this with { Body = body };

    public CardBlock WithBody(string markdownText) => WithBody(new MarkdownTextObject(markdownText));

    [JsonPropertyName("subtext")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TextObject? Subtext
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxSubtextLength);
    }

    public CardBlock WithSubtext(TextObject? subtext) => this with { Subtext = subtext };

    public CardBlock WithSubtext(string markdownText) => WithSubtext(new MarkdownTextObject(markdownText));

    [JsonPropertyName("hero_image")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImageElement? HeroImage
    {
        get;
        init
        {
            ValidateRequiredContent(value, Title, Actions, Body);
            field = value;
        }
    }

    public CardBlock WithHeroImage(ImageElement? heroImage) => this with { HeroImage = heroImage };

    public CardBlock WithHeroImage(string imageUrl, string altText)
    {
        return WithHeroImage(ImageElement.FromImageUrl(altText, imageUrl));
    }

    public CardBlock WithHeroImage(SlackFileObject slackFile, string altText)
    {
        return WithHeroImage(ImageElement.FromSlackFile(altText, slackFile));
    }

    [JsonPropertyName("icon")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ImageElement? Icon
    {
        get;
        init
        {
            ValidateIcons(value, SlackIcon);
            field = value;
        }
    }

    public CardBlock WithIcon(ImageElement? icon) => this with { Icon = icon };

    public CardBlock WithIcon(string imageUrl, string altText)
    {
        return this with { SlackIcon = null, Icon = ImageElement.FromImageUrl(altText, imageUrl) };
    }

    public CardBlock WithIcon(SlackIcon icon) => this with { Icon = null, SlackIcon = new SlackIconObject(icon) };

    [JsonPropertyName("slack_icon")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public SlackIconObject? SlackIcon
    {
        get;
        init
        {
            ValidateIcons(Icon, value);
            field = value;
        }
    }

    public CardBlock WithSlackIcon(SlackIconObject? slackIcon) => this with { SlackIcon = slackIcon };

    [JsonPropertyName("actions")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<ButtonElement>? Actions
    {
        get;
        init
        {
            value = Freeze(value);
            ThrowIfEmptyOrExceedsCount(value, MaxActions);
            ValidateRequiredContent(HeroImage, Title, value, Body);
            field = value;
        }
    }

    public CardBlock WithActions(IEnumerable<ButtonElement?>? actions)
    {
        return this with { Actions = actions.WhereNotNull() };
    }

    public CardBlock WithActions(params ButtonElement?[]? actions)
    {
        return WithActions((IEnumerable<ButtonElement?>?)actions);
    }

    private static void ValidateRequiredContent(
        ImageElement? heroImage,
        TextObject? title,
        IReadOnlyList<ButtonElement>? actions,
        TextObject? body)
    {
        if (heroImage == null && title == null && (actions == null || actions.Count == 0) && body == null)
            throw new ArgumentException(
                "At least one of hero_image, title, actions, or body is required for a CardBlock.");
    }

    private static void ValidateIcons(ImageElement? icon, SlackIconObject? slackIcon)
    {
        if (icon != null && slackIcon != null)
            throw new ArgumentException("Don't specify both icon and slackIcon for CardBlock.");
    }

    public CardBlock Add(params ButtonElement?[] buttons)
    {
        return this with { Actions = [..Actions ?? [], ..buttons.WhereNotNull()] };
    }
}