using SlackBlockKit.Models.CompositionObjects;
using SlackBlockKit.Models.CompositionObjects.TextObjects;

namespace SlackBlockKit;

/// <summary>
/// Creates Block Kit composition objects, e.g. <c>CompositionObjects.Option("Thin", "thin")</c>.
/// </summary>
/// <seealso href="https://docs.slack.dev/reference/block-kit/composition-objects">Slack Composition Objects Documentation</seealso>
public static class CompositionObjects
{
    public static MarkdownTextObject MarkdownText(string text, bool? verbatim = null)
    {
        return new MarkdownTextObject(text, verbatim);
    }

    public static PlainTextObject PlainText(string text, bool? emoji = null)
    {
        return new PlainTextObject(text, emoji);
    }

    public static ConfirmationDialogObject ConfirmationDialog(string title, string text, string confirmText = "OK",
        string denyText = "Cancel")
    {
        return new ConfirmationDialogObject(title, text, confirmText, denyText);
    }

    public static ConversationFilterObject ConversationFilter(params ConversationType[] types)
    {
        return new ConversationFilterObject(types.ToList());
    }

    public static DispatchActionConfigurationObject DispatchActionConfig(params TriggerActions[] triggers)
    {
        return new DispatchActionConfigurationObject(triggers.ToList());
    }

    public static OptionGroupObject OptionGroup(string label, params PlainTextOptionObject?[] options)
    {
        return new OptionGroupObject(label, options.WhereNotNull());
    }

    public static OverflowOptionObject OverflowOption(string text, string value, string? description = null,
        string? url = null)
    {
        return new OverflowOptionObject(text, value, description, url);
    }

    public static PlainTextOptionObject PlainTextOption(string text, string value, string? description = null)
    {
        return new PlainTextOptionObject(text, value, description);
    }

    public static SlackFileObject SlackFileFromId(string id)
    {
        return SlackFileObject.FromId(id);
    }

    public static SlackFileObject SlackFileFromUrl(string url)
    {
        return SlackFileObject.FromUrl(url);
    }

    public static TextOptionObject TextOption(string text, string value, string? description = null)
    {
        return new TextOptionObject(text, value, description);
    }

    public static TextOptionObject TextOption(TextObject text, string value, TextObject? description = null)
    {
        return new TextOptionObject(text, value, description);
    }

    public static WorkflowObject Workflow(string workflowUrl,
        params CustomizableInputParameter?[] parameters)
    {
        var list = parameters.WhereNotNull();
        return new WorkflowObject(workflowUrl, list.Count == 0 ? null : list);
    }
}
