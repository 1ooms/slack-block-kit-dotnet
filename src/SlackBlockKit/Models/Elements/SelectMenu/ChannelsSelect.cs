using System.Text.Json.Serialization;
using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit.Models.Elements.SelectMenu;

/// <summary>
/// Represents a select menu element that allows selecting from a list of public channels in the workspace.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/select-menu-element#channels_select">Slack Channels Select Menu Documentation</seealso>
public record ChannelsSelect : SelectMenuBase
{
    public ChannelsSelect(
        string? actionId = null,
        string? initialChannel = null,
        ConfirmationDialogObject? confirm = null,
        bool? responseUrlEnabled = null,
        bool? focusOnLoad = null,
        PlainTextObject? placeholder = null)
        : base(actionId, placeholder, confirm, focusOnLoad)
    {
        InitialChannel = initialChannel;
        ResponseUrlEnabled = responseUrlEnabled;
    }

    public override string Type => "channels_select";

    [JsonPropertyName("initial_channel")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? InitialChannel { get; init; }

    public ChannelsSelect WithInitialChannel(string? initialChannel) => this with { InitialChannel = initialChannel };

    [JsonPropertyName("response_url_enabled")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ResponseUrlEnabled { get; init; }

    public ChannelsSelect WithResponseUrlEnabled(bool? responseUrlEnabled = true)
    {
        return this with { ResponseUrlEnabled = responseUrlEnabled };
    }
}