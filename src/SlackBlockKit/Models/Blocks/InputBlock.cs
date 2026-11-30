using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.Elements;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents an input block (<c>type: "input"</c>) that collects user input with a label, hint, and an interactive input element.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/input-block">Slack Input Block Documentation</seealso>
public record InputBlock : Block, IMessageBlock, IModalBlock, IHomeBlock, IContainerChildBlock, ILayoutChildBlock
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

    /// <remarks>
    /// Can't be a <see cref="FileInputElement"/> while <see cref="DispatchAction"/> is <c>true</c>.
    /// </remarks>
    [JsonPropertyName("element")]
    public IInputElement Element
    {
        get;
        init
        {
            ThrowIfNull(value);
            ValidateDispatchAction(DispatchAction, value);
            field = value;
        }
    }

    /// <remarks>
    /// Can't be <c>true</c> when <see cref="Element"/> is a <see cref="FileInputElement"/>
    /// </remarks>
    [JsonPropertyName("dispatch_action")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? DispatchAction
    {
        get;
        init
        {
            ValidateDispatchAction(value, Element);
            field = value;
        }
    }

    [JsonPropertyName("hint")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PlainTextObject? Hint
    {
        get;
        init => field = ThrowIfExceedsLength(value, MaxHintLength);
    }

    [JsonPropertyName("optional")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? Optional { get; init; }

    public InputBlock WithLabel(PlainTextObject label) => this with { Label = label };

    public InputBlock WithElement(IInputElement element) => this with { Element = element };

    public InputBlock WithDispatchAction(bool? dispatchAction = true) => this with { DispatchAction = dispatchAction };

    public InputBlock WithHint(PlainTextObject? hint) => this with { Hint = hint };

    public InputBlock WithOptional(bool? optional = true) => this with { Optional = optional };

    private static void ValidateDispatchAction(
        bool? dispatchAction,
        IInputElement? element,
        [CallerMemberName] string? propertyName = null)
    {
        if (dispatchAction == true && element is FileInputElement)
            throw new ArgumentException("DispatchAction cannot be true when Element is a FileInputElement.",
                propertyName);
    }
}