using System.Text.Json.Serialization;
using SlackBlockKit.Models.Blocks;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit.Models.Surfaces;

/// <summary>
/// Represents a modal view (<c>type: "modal"</c>), opened with the <c>views.open</c>, <c>views.update</c>
/// and <c>views.push</c> Web API methods.
/// </summary>
/// <seealso href="https://docs.slack.dev/surfaces/modals">Slack Modals Documentation</seealso>
/// <seealso href="https://docs.slack.dev/reference/views/modal-views">Slack Modal View Reference</seealso>
public record ModalSurface
{
    private const int MaxTitleLength = 24;
    private const int MaxButtonTextLength = 24;
    private const int MaxBlocks = 100;
    private const int MaxPrivateMetadataLength = 3000;
    private const int MaxCallbackIdLength = 255;

    [JsonConstructor]
    public ModalSurface(
        PlainTextObject title,
        IReadOnlyList<IModalBlock> blocks,
        PlainTextObject? submit = null,
        PlainTextObject? close = null,
        string? callbackId = null,
        string? privateMetadata = null,
        bool? clearOnClose = null,
        bool? notifyOnClose = null,
        string? externalId = null,
        bool? submitDisabled = null)
    {
        Title = title;
        Blocks = blocks;
        Submit = submit;
        Close = close;
        CallbackId = callbackId;
        PrivateMetadata = privateMetadata;
        ClearOnClose = clearOnClose;
        NotifyOnClose = notifyOnClose;
        ExternalId = externalId;
        SubmitDisabled = submitDisabled;
    }

    public ModalSurface(
        string title,
        IReadOnlyList<IModalBlock> blocks,
        string? submit = null,
        string? close = null,
        string? callbackId = null,
        string? privateMetadata = null,
        bool? clearOnClose = null,
        bool? notifyOnClose = null,
        string? externalId = null,
        bool? submitDisabled = null)
        : this(
            new PlainTextObject(title),
            blocks,
            submit != null ? new PlainTextObject(submit) : null,
            close != null ? new PlainTextObject(close) : null,
            callbackId,
            privateMetadata,
            clearOnClose,
            notifyOnClose,
            externalId,
            submitDisabled)
    {
    }

    /// <remarks>
    /// A plain read-only property rather than a polymorphic discriminator, so it's always written and is ignored
    /// when reading, wherever it appears in the JSON Slack sends.
    /// </remarks>
    [JsonPropertyName("type")]
    public string Type => "modal";

    [JsonPropertyName("title")]
    public PlainTextObject Title
    {
        get;
        init => field = ThrowIfNullOrExceedsLength(value, MaxTitleLength);
    }

    [JsonPropertyName("blocks")]
    public IReadOnlyList<IModalBlock> Blocks
    {
        get;
        init => field = ThrowIfNullOrExceedsCount(Freeze(value), MaxBlocks);
    }

    [JsonPropertyName("submit")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PlainTextObject? Submit
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxButtonTextLength);
    }

    [JsonPropertyName("close")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PlainTextObject? Close
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxButtonTextLength);
    }

    [JsonPropertyName("callback_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? CallbackId
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxCallbackIdLength);
    }

    [JsonPropertyName("private_metadata")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PrivateMetadata
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxPrivateMetadataLength);
    }

    [JsonPropertyName("clear_on_close")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ClearOnClose { get; init; }

    [JsonPropertyName("notify_on_close")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? NotifyOnClose { get; init; }

    [JsonPropertyName("external_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ExternalId { get; init; }

    [JsonPropertyName("submit_disabled")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? SubmitDisabled { get; init; }
}