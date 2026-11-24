using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.CompositionObjects;

/// <summary>
/// Specifies the type of conversation to include in a conversation filter.
/// </summary>
public enum ConversationType
{
    Im,
    Mpim,
    Private,
    Public
}

/// <summary>
/// Provides a filter for conversation lists in a conversations select menu.
/// <para>At least one filter property must be supplied.</para>
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/composition-objects/conversation-filter-object">Slack Conversation Filter Documentation</seealso>
public record ConversationFilterObject : CompositionObject
{
    public ConversationFilterObject(
        IReadOnlyList<ConversationType>? include = null,
        bool? excludeExternalSharedChannels = null,
        bool? excludeBotUsers = null)
    {
        ValidateAtLeastOne(include, excludeExternalSharedChannels, excludeBotUsers);

        if (include != null) Include = include;
        if (excludeExternalSharedChannels != null) ExcludeExternalSharedChannels = excludeExternalSharedChannels;
        if (excludeBotUsers != null) ExcludeBotUsers = excludeBotUsers;
    }

    [JsonPropertyName("include")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<ConversationType>? Include
    {
        get;
        init
        {
            value = Freeze(value);
            ThrowIfEmpty(value);
            ValidateAtLeastOne(value, ExcludeExternalSharedChannels, ExcludeBotUsers);
            field = value;
        }
    }

    [JsonPropertyName("exclude_external_shared_channels")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ExcludeExternalSharedChannels
    {
        get;
        init
        {
            ValidateAtLeastOne(Include, value, ExcludeBotUsers);
            field = value;
        }
    }

    [JsonPropertyName("exclude_bot_users")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? ExcludeBotUsers
    {
        get;
        init
        {
            ValidateAtLeastOne(Include, ExcludeExternalSharedChannels, value);
            field = value;
        }
    }

    private static void ValidateAtLeastOne(IReadOnlyList<ConversationType>? include,
        bool? excludeExternalSharedChannels,
        bool? excludeBotUsers)
    {
        if (include == null && excludeExternalSharedChannels == null && excludeBotUsers == null)
        {
            throw new ArgumentException(
                "At least one filter property ('include', 'excludeExternalSharedChannels', or 'excludeBotUsers') must be provided.");
        }
    }
}