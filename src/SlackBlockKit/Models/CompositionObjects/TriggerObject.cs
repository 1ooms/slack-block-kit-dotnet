using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.CompositionObjects;

/// <summary>
/// Defines a trigger object used in workflow buttons to invoke Slack workflows.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/composition-objects/trigger-object">Slack Trigger Object Documentation</seealso>
public record TriggerObject : CompositionObject
{
    private const int MaxParameters = 10;

    [JsonConstructor]
    public TriggerObject(string url, IReadOnlyList<CustomizableInputParameter>? customizableInputParameters = null)
    {
        Url = url;
        CustomizableInputParameters = customizableInputParameters;
    }

    public TriggerObject(string url, Dictionary<string, string> parameters)
        : this(url, parameters.Select(kv => new CustomizableInputParameter(kv.Key, kv.Value)).ToList())
    {
    }

    [JsonPropertyName("url")]
    public string Url
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    public TriggerObject WithUrl(string url) => this with { Url = url };

    [JsonPropertyName("customizable_input_parameters")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<CustomizableInputParameter>? CustomizableInputParameters
    {
        get;
        init => field = ThrowIfEmptyOrExceedsCount(Freeze(value), MaxParameters);
    }

    public TriggerObject WithCustomizableInputParameters(
        IReadOnlyList<CustomizableInputParameter>? customizableInputParameters)
    {
        return this with { CustomizableInputParameters = customizableInputParameters };
    }
}

/// <summary>
/// Defines an input parameter passed to a customizable workflow trigger.
/// </summary>
public record CustomizableInputParameter
{
    public CustomizableInputParameter(string name, string value)
    {
        Name = name;
        Value = value;
    }

    [JsonPropertyName("name")]
    public string Name
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    public CustomizableInputParameter WithName(string name) => this with { Name = name };

    [JsonPropertyName("value")]
    public string Value
    {
        get;
        init => field = ThrowIfNullOrEmpty(value);
    }

    public CustomizableInputParameter WithValue(string value) => this with { Value = value };
}