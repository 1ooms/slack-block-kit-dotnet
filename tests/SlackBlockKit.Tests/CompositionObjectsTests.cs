namespace SlackBlockKit.Tests;

public class CompositionObjectsTests
{
    [Fact]
    public void Option_CreatesPlainTextOption()
    {
        var option = CompositionObjects.PlainTextOption("Thin", "thin", "Crispy");

        Assert.Equal(("Thin", "thin", "Crispy"), (option.Text.Text, option.Value, option.Description!.Text));
    }

    [Fact]
    public void TextOption_FromStrings_UsesPlainText()
    {
        var option = CompositionObjects.TextOption("Small", "s", "Fits one");

        Assert.Equal(("Small", "s", "Fits one"), (option.Text.Text, option.Value, option.Description!.Text));
        Assert.IsType<PlainTextObject>(option.Text);
        Assert.IsType<PlainTextObject>(option.Description);
    }

    [Fact]
    public void TextOption_FromTextObjects_KeepsMarkdown()
    {
        var option = CompositionObjects.TextOption(new MarkdownTextObject("*Small*"), "s",
            new MarkdownTextObject("_Fits one_"));

        Assert.Equal("*Small*", Assert.IsType<MarkdownTextObject>(option.Text).Text);
        Assert.Equal("_Fits one_", Assert.IsType<MarkdownTextObject>(option.Description).Text);
    }

    [Fact]
    public void OverflowOption_SetsUrl()
    {
        var option = CompositionObjects.OverflowOption("Docs", "docs", url: "https://example.com/docs");

        Assert.Equal(("Docs", "https://example.com/docs"), (option.Text.Text, option.Url));
    }

    [Fact]
    public void OptionGroup_CollectsOptionsAndSkipsNulls()
    {
        var group = CompositionObjects.OptionGroup("Classic", CompositionObjects.PlainTextOption("Thin", "thin"), null);

        Assert.Equal("Classic", group.Label.Text);
        Assert.Single(group.Options);
    }

    [Fact]
    public void Confirm_UsesDefaultButtonTexts()
    {
        var confirm = CompositionObjects.ConfirmationDialog("Sure?", "This can't be undone.");

        Assert.Equal(("Sure?", "OK", "Cancel"), (confirm.Title.Text, confirm.Confirm.Text, confirm.Deny.Text));
        Assert.Equal("Delete", CompositionObjects.ConfirmationDialog("Sure?", "Gone.", "Delete", "Keep").Confirm.Text);
    }

    [Fact]
    public void ConversationFilter_IncludesTypes()
    {
        var filter = CompositionObjects.ConversationFilter(ConversationType.Public, ConversationType.Private);

        Assert.Equal([ConversationType.Public, ConversationType.Private], filter.Include!);
        Assert.Throws<ArgumentException>(() => CompositionObjects.ConversationFilter());
    }

    [Fact]
    public void DispatchActionConfig_SetsTriggers()
    {
        var config = CompositionObjects.DispatchActionConfig(TriggerActions.OnEnterPressed);

        Assert.Equal([TriggerActions.OnEnterPressed], config.TriggerActionsOn);
    }

    [Fact]
    public void Workflow_SetsTriggerUrlAndParameters()
    {
        var workflow = CompositionObjects.Workflow("https://slack.com/shortcuts/Ft0123/abc",
            new CustomizableInputParameter("env", "prod"), null);

        Assert.Equal("https://slack.com/shortcuts/Ft0123/abc", workflow.Trigger.Url);
        Assert.Equal("env", Assert.Single(workflow.Trigger.CustomizableInputParameters!).Name);
        Assert.Null(CompositionObjects.Workflow("https://slack.com/shortcuts/Ft0123/abc").Trigger
            .CustomizableInputParameters);
    }

    [Fact]
    public void SlackFileFromId_SetsOnlyTheId()
    {
        var file = CompositionObjects.SlackFileFromId("F0123ABCD");

        Assert.Equal("F0123ABCD", file.Id);
        Assert.Null(file.Url);
    }

    [Fact]
    public void SlackFileFromUrl_SetsOnlyTheUrl()
    {
        var file = CompositionObjects.SlackFileFromUrl("https://files.slack.com/files-pri/T0-F0/logo.png");

        Assert.Equal("https://files.slack.com/files-pri/T0-F0/logo.png", file.Url);
        Assert.Null(file.Id);
    }

    [Fact]
    public void EveryCompositionObject_HasAFactoryMethod()
    {
        AssertEveryModelHasAFactoryMethod(typeof(CompositionObjects),
            type => type.IsSubclassOf(typeof(CompositionObject)),
            // Converts implicitly from a SlackIcon value, and a SlackIcon(...) method would hide the SlackIcon enum
            // (`WithIcon(SlackIcon.Star)`) when CompositionObjects is imported with `using static`.
            typeof(SlackIconObject),
            // Created by Workflow(...), which wraps it in a WorkflowObject.
            typeof(TriggerObject));
    }
}
