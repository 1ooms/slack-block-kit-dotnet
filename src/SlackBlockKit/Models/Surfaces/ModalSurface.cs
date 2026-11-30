using System.Text.Json.Serialization;
using SlackBlockKit.Models.Blocks;
using SlackBlockKit.Models.CompositionObjects;
using static SlackBlockKit.Models.Surfaces.SurfaceValidation;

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
        // Submit goes before Blocks, so a modal with input blocks can be created in one call.
        Submit = submit;
        Blocks = blocks;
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

    /// <summary>
    /// Creates a modal titled <paramref name="title"/> without blocks, to add them fluently, e.g.
    /// <c>new ModalSurface("Feedback").WithSubmit("Send").Input("Comments", input => input.PlainText("comments"))</c>.
    /// </summary>
    public ModalSurface(string title) : this(title, [])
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

    /// <remarks>
    /// <list type="bullet">
    /// <item>
    /// At most 100 blocks. Source:
    /// <see href="https://docs.slack.dev/reference/views/modal-views">Modal view reference</see>.
    /// </item>
    /// <item>
    /// <c>block_id</c>s must be unique. Source: the <c>block_id</c> field on every block page, e.g.
    /// <see href="https://docs.slack.dev/reference/block-kit/blocks/input-block">Input block</see>.
    /// </item>
    /// <item>
    /// Blocks inside a layout, and in its fallback, must also be allowed in modals. Source:
    /// <see href="https://docs.slack.dev/reference/block-kit/blocks/layout-block">Layout block</see>.
    /// </item>
    /// <item>
    /// Only one element may set <c>focus_on_load</c> to <c>true</c>. Source: the
    /// <c>focus_on_load</c> field on every input element page, e.g.
    /// <see href="https://docs.slack.dev/reference/block-kit/block-elements/plain-text-input-element">Plain-text input element</see>.
    /// </item>
    /// <item>
    /// Input blocks require <see cref="Submit"/>, so set <see cref="Submit"/> before adding input blocks. Source:
    /// <see href="https://docs.slack.dev/reference/views/modal-views">Modal view reference</see>.
    /// </item>
    /// </list>
    /// </remarks>
    [JsonPropertyName("blocks")]
    public IReadOnlyList<IModalBlock> Blocks
    {
        get;
        init
        {
            value = ThrowIfNullOrExceedsCount(Freeze(value), MaxBlocks);
            var blocks = value.OfType<Block>().ToList();
            ThrowIfDuplicateBlockIds(blocks, nameof(Blocks));
            ThrowIfChildBlocksNotAllowed<IModalBlock>(blocks, "modals", nameof(Blocks));
            ThrowIfMultipleFocusOnLoad(blocks, nameof(Blocks));

            if (Submit == null && ContainsBlock<InputBlock>(blocks))
                throw new ArgumentException(
                    $"{nameof(Blocks)} cannot contain an input block while {nameof(Submit)} is null. Set {nameof(Submit)} before adding input blocks.",
                    nameof(Blocks));

            field = value;
        }
    }

    /// <remarks>
    /// Required when <see cref="Blocks"/> contains an input block. Source:
    /// <see href="https://docs.slack.dev/reference/views/modal-views">Modal view reference</see>.
    /// </remarks>
    [JsonPropertyName("submit")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PlainTextObject? Submit
    {
        get;
        init
        {
            if (value == null && Blocks != null && ContainsBlock<InputBlock>(Blocks.OfType<Block>()))
                throw new ArgumentException(
                    $"{nameof(Submit)} is required when {nameof(Blocks)} contains an input block.", nameof(Submit));

            field = ThrowIfExceedsLength(value, MaxButtonTextLength);
        }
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

    public ModalSurface WithTitle(PlainTextObject title) => this with { Title = title };

    public ModalSurface WithBlocks(IEnumerable<IModalBlock?> blocks) => this with { Blocks = blocks.WhereNotNull() };

    public ModalSurface WithBlocks(params IModalBlock?[] blocks)
    {
        return WithBlocks((IEnumerable<IModalBlock?>)blocks);
    }

    public ModalSurface WithSubmit(PlainTextObject? submit) => this with { Submit = submit };

    public ModalSurface WithClose(PlainTextObject? close) => this with { Close = close };

    public ModalSurface WithCallbackId(string? callbackId) => this with { CallbackId = callbackId };

    public ModalSurface WithPrivateMetadata(string? privateMetadata) => this with { PrivateMetadata = privateMetadata };

    public ModalSurface WithClearOnClose(bool? clearOnClose = true) => this with { ClearOnClose = clearOnClose };

    public ModalSurface WithNotifyOnClose(bool? notifyOnClose = true) => this with { NotifyOnClose = notifyOnClose };

    public ModalSurface WithExternalId(string? externalId) => this with { ExternalId = externalId };

    public ModalSurface WithSubmitDisabled(bool? submitDisabled = true)
    {
        return this with { SubmitDisabled = submitDisabled };
    }

    /// <summary>Returns a copy with <paramref name="blocks"/> appended to <see cref="Blocks"/>, skipping <c>null</c> items.</summary>
    public ModalSurface Add(params IModalBlock?[] blocks) =>
        this with { Blocks = [.. Blocks, .. blocks.WhereNotNull()] };

    /// <summary>Serializes the modal view to the JSON Slack expects, with <see cref="SlackSerializer"/>.</summary>
    public string ToJson(bool indented = false) => SlackSerializer.Serialize(this, indented);
}