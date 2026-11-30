using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.Elements;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents an input block (<c>type: "input"</c>) that collects user input with a label, hint, and an interactive input element.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/input-block">Slack Input Block Documentation</seealso>
public record InputBlock : Block, IMessageBlock, IModalBlock, IHomeBlock, IContainerChildBlock
{
    private const int MaxLabelLength = 2000;
    private const int MaxHintLength = 2000;

    [JsonConstructor]
    public InputBlock(
        PlainTextObject label,
        IInputElement element,
        string? blockId = null,
        bool? dispatchAction = null,
        PlainTextObject? hint = null,
        bool? optional = null)
    {
        Label = label;
        Element = element;
        BlockId = blockId;
        DispatchAction = dispatchAction;
        Hint = hint;
        Optional = optional;
    }

    public InputBlock(
        string label,
        IInputElement element,
        string? blockId = null,
        bool? dispatchAction = null,
        string? hint = null,
        bool? optional = null)
        : this(
            new PlainTextObject(label),
            element,
            blockId,
            dispatchAction,
            hint != null ? new PlainTextObject(hint) : null,
            optional)
    {
    }

    public override string Type => "input";

    [JsonPropertyName("label")]
    public PlainTextObject Label
    {
        get;
        init => field = ThrowIfNullOrExceedsLength(value, MaxLabelLength);
    }

    public InputBlock WithLabel(PlainTextObject label) => this with { Label = label };

    [JsonPropertyName("element")]
    public IInputElement Element
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public InputBlock WithElement(IInputElement element) => this with { Element = element };

    [JsonPropertyName("dispatch_action")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? DispatchAction { get; init; }

    public InputBlock WithDispatchAction(bool? dispatchAction = true) => this with { DispatchAction = dispatchAction };

    [JsonPropertyName("hint")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PlainTextObject? Hint
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxHintLength);
    }

    public InputBlock WithHint(PlainTextObject? hint) => this with { Hint = hint };

    [JsonPropertyName("optional")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Optional { get; init; }

    public InputBlock WithOptional(bool? optional = true) => this with { Optional = optional };
}