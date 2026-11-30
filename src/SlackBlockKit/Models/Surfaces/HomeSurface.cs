using System.Text.Json.Serialization;
using SlackBlockKit.Models.Blocks;
using static SlackBlockKit.Models.Surfaces.SurfaceValidation;

namespace SlackBlockKit.Models.Surfaces;

/// <summary>
/// Represents an App Home tab view (<c>type: "home"</c>), published with the <c>views.publish</c> Web API method.
/// </summary>
/// <seealso href="https://docs.slack.dev/surfaces/app-home">Slack App Home Documentation</seealso>
/// <seealso href="https://docs.slack.dev/reference/views/home-tab-views">Slack Home Tab View Reference</seealso>
public record HomeSurface
{
    private const int MaxBlocks = 100;
    private const int MaxPrivateMetadataLength = 3000;
    private const int MaxCallbackIdLength = 255;

    [JsonConstructor]
    public HomeSurface(
        IReadOnlyList<IHomeBlock> blocks,
        string? privateMetadata = null,
        string? callbackId = null,
        string? externalId = null)
    {
        Blocks = blocks;
        PrivateMetadata = privateMetadata;
        CallbackId = callbackId;
        ExternalId = externalId;
    }

    public HomeSurface(params IHomeBlock[] blocks)
        : this(blocks.ToList())
    {
    }

    /// <remarks>
    /// A plain read-only property rather than a polymorphic discriminator, so it's always written and is ignored
    /// when reading, wherever it appears in the JSON Slack sends.
    /// </remarks>
    [JsonPropertyName("type")]
    public string Type => "home";

    /// <remarks>
    /// <list type="bullet">
    /// <item>
    /// At most 100 blocks. Source: <see href="https://docs.slack.dev/surfaces/app-home">App Home</see>.
    /// </item>
    /// <item>
    /// Top-level <c>block_id</c>s must be unique. Source: the <c>block_id</c> field on every block page, e.g.
    /// <see href="https://docs.slack.dev/reference/block-kit/blocks/section-block">Section block</see>.
    /// </item>
    /// <item>
    /// Only one element may set <c>focus_on_load</c> to <c>true</c>, including elements inside containers and layouts. Source:
    /// the <c>focus_on_load</c> field on every input element page, e.g.
    /// <see href="https://docs.slack.dev/reference/block-kit/block-elements/plain-text-input-element">Plain-text input element</see>.
    /// </item>
    /// <item>
    /// Blocks inside a container or layout, and in a layout's fallback, must also be allowed in Home tabs. Source:
    /// <see href="https://docs.slack.dev/reference/block-kit/blocks/layout-block">Layout block</see>.
    /// </item>
    /// </list>
    /// The message limits on data visualization blocks and on characters across all tables aren't applied: the docs
    /// only state them for messages, and manual tests show these don't apply for Home Tabs.
    /// </remarks>
    [JsonPropertyName("blocks")]
    public IReadOnlyList<IHomeBlock> Blocks
    {
        get;
        init
        {
            value = ThrowIfNullOrExceedsCount(Freeze(value), MaxBlocks);
            var blocks = value.OfType<Block>().ToList();
            ThrowIfDuplicateBlockIds(blocks, nameof(Blocks));
            ThrowIfChildBlocksNotAllowed<IHomeBlock>(blocks, "Home tabs", nameof(Blocks));
            ThrowIfMultipleFocusOnLoad(blocks, nameof(Blocks));
            field = value;
        }
    }

    [JsonPropertyName("private_metadata")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PrivateMetadata
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxPrivateMetadataLength);
    }

    [JsonPropertyName("callback_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CallbackId
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxCallbackIdLength);
    }

    [JsonPropertyName("external_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExternalId { get; init; }

    public HomeSurface WithBlocks(IEnumerable<IHomeBlock?> blocks) => this with { Blocks = blocks.WhereNotNull() };

    public HomeSurface WithBlocks(params IHomeBlock?[] blocks)
    {
        return WithBlocks((IEnumerable<IHomeBlock?>)blocks);
    }

    public HomeSurface WithPrivateMetadata(string? privateMetadata) => this with { PrivateMetadata = privateMetadata };

    public HomeSurface WithCallbackId(string? callbackId) => this with { CallbackId = callbackId };

    public HomeSurface WithExternalId(string? externalId) => this with { ExternalId = externalId };

    /// <summary>Returns a copy with <paramref name="blocks"/> appended to <see cref="Blocks"/>, skipping <c>null</c> items.</summary>
    public HomeSurface Add(params IHomeBlock?[] blocks) => this with { Blocks = [.. Blocks, .. blocks.WhereNotNull()] };

    /// <summary>Serializes the App Home view to the JSON Slack expects, with <see cref="SlackSerializer"/>.</summary>
    public string ToJson(bool indented = false) => SlackSerializer.Serialize(this, indented);
}