using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Base class for AI citation details objects used in citation elements.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/citation-element">Slack Citation Element Documentation</seealso>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "citation_type")]
[JsonDerivedType(typeof(FileCitationDetails), "file")]
[JsonDerivedType(typeof(ExternalCitationDetails), "external")]
[JsonDerivedType(typeof(WebCitationDetails), "web")]
[JsonDerivedType(typeof(MessageCitationDetails), "message")]
[JsonDerivedType(typeof(MemoryCitationDetails), "memory")]
public abstract record CitationDetails
{
    [JsonIgnore] public abstract string CitationType { get; }
}

/// <summary>
/// Represents file citation details for an AI citation element.
/// </summary>
public record FileCitationDetails : CitationDetails
{
    public FileCitationDetails(string fileId, string? descriptor = null)
    {
        FileId = fileId;
        Descriptor = descriptor;
    }

    [JsonIgnore] public override string CitationType => "file";

    [JsonPropertyName("file_id")]
    public string FileId
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public FileCitationDetails WithFileId(string fileId) => this with { FileId = fileId };

    [JsonPropertyName("descriptor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Descriptor { get; init; }

    public FileCitationDetails WithDescriptor(string? descriptor) => this with { Descriptor = descriptor };
}

/// <summary>
/// Represents external application citation details for an AI citation element.
/// </summary>
public record ExternalCitationDetails : CitationDetails
{
    public ExternalCitationDetails(string appName, string appIconUrl)
    {
        AppName = appName;
        AppIconUrl = appIconUrl;
    }

    [JsonIgnore] public override string CitationType => "external";

    [JsonPropertyName("app_name")]
    public string AppName
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public ExternalCitationDetails WithAppName(string appName) => this with { AppName = appName };

    [JsonPropertyName("app_icon_url")]
    public string AppIconUrl
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value);
            field = value;
        }
    }

    public ExternalCitationDetails WithAppIconUrl(string appIconUrl) => this with { AppIconUrl = appIconUrl };
}

/// <summary>
/// Represents web source citation details for an AI citation element.
/// </summary>
public record WebCitationDetails : CitationDetails
{
    public WebCitationDetails(string displayName, string? title = null, string? snippet = null)
    {
        DisplayName = displayName;
        Title = title;
        Snippet = snippet;
    }

    [JsonIgnore] public override string CitationType => "web";

    [JsonPropertyName("display_name")]
    public string DisplayName
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public WebCitationDetails WithDisplayName(string displayName) => this with { DisplayName = displayName };

    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }

    public WebCitationDetails WithTitle(string? title) => this with { Title = title };

    [JsonPropertyName("snippet")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Snippet { get; init; }

    public WebCitationDetails WithSnippet(string? snippet) => this with { Snippet = snippet };
}

/// <summary>
/// Represents message citation details for an AI citation element.
/// </summary>
public record MessageCitationDetails : CitationDetails
{
    public MessageCitationDetails(string channel, string messageTs)
    {
        Channel = channel;
        MessageTs = messageTs;
    }

    [JsonIgnore] public override string CitationType => "message";

    [JsonPropertyName("channel")]
    public string Channel
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public MessageCitationDetails WithChannel(string channel) => this with { Channel = channel };

    [JsonPropertyName("message_ts")]
    public string MessageTs
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public MessageCitationDetails WithMessageTs(string messageTs) => this with { MessageTs = messageTs };
}

/// <summary>
/// Represents memory citation details for an AI citation element.
/// </summary>
public record MemoryCitationDetails : CitationDetails
{
    public MemoryCitationDetails(string memoryId)
    {
        MemoryId = memoryId;
    }

    [JsonIgnore] public override string CitationType => "memory";

    [JsonPropertyName("memory_id")]
    public string MemoryId
    {
        get;
        init => field = ThrowIfNull(value);
    }

    public MemoryCitationDetails WithMemoryId(string memoryId) => this with { MemoryId = memoryId };
}