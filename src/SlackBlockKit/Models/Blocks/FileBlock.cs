using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Blocks;

/// <summary>
/// Represents a file block (<c>type: "file"</c>) that displays a remote file shared into Slack.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/blocks/file-block">Slack File Block Documentation</seealso>
public record FileBlock : Block, IMessageBlock, IContainerChildBlock, ILayoutChildBlock
{
    public FileBlock(string externalId, string source = "remote", string? blockId = null)
    {
        ExternalId = externalId;
        Source = source;
        BlockId = blockId;
    }

    public override string Type => "file";

    [JsonPropertyName("external_id")]
    public string ExternalId
    {
        get;
        init => field = ThrowIfNull(value);
    }

    [JsonPropertyName("source")]
    public string Source
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public FileBlock WithExternalId(string externalId) => this with { ExternalId = externalId };

    public FileBlock WithSource(string source) => this with { Source = source };
}