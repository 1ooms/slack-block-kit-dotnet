using System.Text.Json.Serialization;
using SlackBlockKit.Models.Blocks;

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

    [JsonPropertyName("blocks")]
    public IReadOnlyList<IHomeBlock> Blocks
    {
        get;
        init => field = ThrowIfNullOrExceedsCount(Freeze(value), MaxBlocks);
    }

    public HomeSurface WithBlocks(IEnumerable<IHomeBlock?> blocks) => this with { Blocks = blocks.WhereNotNull() };

    public HomeSurface WithBlocks(params IHomeBlock?[] blocks)
    {
        return WithBlocks((IEnumerable<IHomeBlock?>)blocks);
    }

    [JsonPropertyName("private_metadata")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PrivateMetadata
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxPrivateMetadataLength);
    }

    public HomeSurface WithPrivateMetadata(string? privateMetadata) => this with { PrivateMetadata = privateMetadata };

    [JsonPropertyName("callback_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CallbackId
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxCallbackIdLength);
    }

    public HomeSurface WithCallbackId(string? callbackId) => this with { CallbackId = callbackId };

    [JsonPropertyName("external_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExternalId { get; init; }

    public HomeSurface WithExternalId(string? externalId) => this with { ExternalId = externalId };

    /// <summary>Returns a copy with <paramref name="blocks"/> appended to <see cref="Blocks"/>, skipping <c>null</c> items.</summary>
    public HomeSurface Add(params IHomeBlock?[] blocks) => this with { Blocks = [..Blocks, ..blocks.WhereNotNull()] };
}