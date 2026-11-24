using System.Text.Json.Serialization;

namespace SlackBlockKit.Models.Elements;

/// <summary>
/// Represents a file input element that allows users to upload files.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/block-elements/file-input-element">Slack File Input Element Documentation</seealso>
public record FileInputElement : ActionElement, IInputElement
{
    private const int MaxAllowedFiles = 10;

    public FileInputElement(
        string? actionId = null,
        IReadOnlyList<string>? filetypes = null,
        int? maxFiles = null)
    {
        ActionId = actionId;
        Filetypes = filetypes;
        MaxFiles = maxFiles;
    }

    public override string Type => "file_input";

    [JsonPropertyName("filetypes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? Filetypes
    {
        get;
        init => field = Freeze(value);
    }

    public FileInputElement WithFiletypes(IEnumerable<string?>? filetypes)
    {
        return this with { Filetypes = filetypes.WhereNotNull() };
    }

    public FileInputElement WithFiletypes(params string?[]? filetypes)
    {
        return WithFiletypes((IEnumerable<string?>?)filetypes);
    }

    [JsonPropertyName("max_files")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? MaxFiles
    {
        get;
        init
        {
            if (value != null && (value < 1 || value > MaxAllowedFiles))
                throw new ArgumentException($"MaxFiles must be between 1 and {MaxAllowedFiles}.", nameof(value));
            field = value;
        }
    }

    public FileInputElement WithMaxFiles(int? maxFiles) => this with { MaxFiles = maxFiles };
}