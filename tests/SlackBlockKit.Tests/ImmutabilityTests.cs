using System.Collections;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace SlackBlockKit.Tests;

/// <summary>
/// Validation only holds if a model can't change after it was validated. These tests check that every property is
/// init-only, and that every collection is a read-only copy that neither the caller nor a cast can change.
/// </summary>
public class ImmutabilityTests
{
    private const BindingFlags DeclaredInstance =
        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    [Fact]
    public void Properties_CanOnlyBeSetDuringInitialization()
    {
        var offenders = ModelProperties()
            .Where(property => property.SetMethod is { } setter && !IsInitOnly(setter))
            .Select(NameOf)
            .ToList();

        Assert.True(offenders.Count == 0, $"Settable after construction: {string.Join(", ", offenders)}");
    }

    [Fact]
    public void CollectionProperties_AreReadOnlyLists()
    {
        var offenders = ModelProperties()
            .Where(property => IsCollection(property.PropertyType) && !IsReadOnlyListType(property.PropertyType))
            .Select(NameOf)
            .ToList();

        Assert.True(offenders.Count == 0, $"Not an IReadOnlyList<T>: {string.Join(", ", offenders)}");
    }

    /// <summary>
    /// Walks every sample model, and the same model after a JSON round trip, and checks that each collection it
    /// holds is a <see cref="ReadOnlyCollection{T}"/> made by <c>Validation.Freeze</c>. Fails as well when a
    /// collection property isn't reached by any sample, so a new one can't go unchecked.
    /// </summary>
    [Fact]
    public void EveryCollectionProperty_StoresAReadOnlyCopy()
    {
        var checkedProperties = new HashSet<string>();
        var mutable = new List<string>();

        foreach (var model in SampleModels())
        {
            var deserialized = JsonSerializer.Deserialize(SlackSerializer.Serialize(model), model.GetType(),
                SlackSerializer.Options)!;

            Walk(model, "", checkedProperties, mutable, new HashSet<object>(ReferenceEqualityComparer.Instance));
            Walk(deserialized, "(deserialized) ", checkedProperties, mutable,
                new HashSet<object>(ReferenceEqualityComparer.Instance));
        }

        var unchecked_ = ModelProperties()
            .Where(property => property.GetMethod?.IsPublic == true && IsCollection(property.PropertyType))
            .Select(NameOf)
            .Where(name => !checkedProperties.Contains(name))
            .ToList();

        Assert.True(mutable.Count == 0, $"Not a read-only copy: {string.Join(", ", mutable)}");
        Assert.True(unchecked_.Count == 0, $"No sample sets: {string.Join(", ", unchecked_)}");
    }

    [Fact]
    public void Constructor_IgnoresLaterChangesToTheCallersList()
    {
        var elements = new List<IActionsElement> { new ButtonElement("Go", "go") };
        var block = new ActionsBlock(elements);

        elements.Add(new ButtonElement("Other", "other"));

        Assert.Single(block.Elements);
    }

    [Fact]
    public void Constructor_IgnoresLaterChangesToTheCallersRows()
    {
        var row = new List<ITableCell> { new RawTextCell("a") };
        var rows = new List<IReadOnlyList<ITableCell>> { row };
        var block = new TableBlock(rows);

        row.Add(new RawTextCell("b"));
        rows.Add(row);

        Assert.Single(block.Rows);
        Assert.Single(block.Rows[0]);
    }

    private static IEnumerable<object> SampleModels() =>
    [
        new ActionsBlock([new ButtonElement("Go", "go")]),
        new CardBlock(title: new PlainTextObject("Card"), actions: [new ButtonElement("Go", "go")]),
        new CarouselBlock([new CardBlock(title: new PlainTextObject("Card"))]),
        new ContainerBlock([new SectionBlock("Child")], new PlainTextObject("Title")),
        new ContextBlock([new PlainTextObject("Text")]),
        new LayoutBlock("Label", [new LayoutRow([new LayoutItem(new DividerBlock())])],
            fallback: [new DividerBlock()]),
        new ContextActionsBlock([
            new IconButtonElement(IconButtonIcon.Trash, new PlainTextObject("Delete"), visibleToUserIds: ["U1"])
        ]),
        new DataTableBlock("Caption", [[new RawTextCell("a")]]),
        new TableBlock([[new RawTextCell("a")]], [new TableBlock.ColumnSetting(ColumnAlignment.Left)]),
        new DataVisualizationBlock("Bar",
            new BarChart([new ChartDataSeries("2024", [new ChartDataPoint("Q1", 1)])], new ChartAxisConfig(["Q1"]))),
        new DataVisualizationBlock("Pie", new PieChart([new ChartSegment("Apples", 1)])),
        new PlanBlock("Plan", [
            new TaskCardBlock("t1", "Task", TaskCardStatus.Complete,
                sources: [new UrlSourceElement("https://example.com", "Source")])
        ]),
        new RichTextBlock([
            new RichTextSectionElement([new TextElement("a")]),
            new RichTextListElement([new RichTextSectionElement([new TextElement("b")])]),
            new RichTextPreformattedElement([new TextElement("c")]),
            new RichTextQuoteElement([new TextElement("d")])
        ]),
        new SectionBlock(new PlainTextObject("Text"), [new PlainTextObject("Field")]),
        new CheckboxesElement([TextOption("a")], initialOptions: [TextOption("a")], visibleToUserIds: ["U1"]),
        new RadioButtonGroupElement([TextOption("a")]),
        new OverflowMenuElement([OverflowOption("a")]),
        new StaticSelect(options: [Option("a")]),
        new StaticSelect(optionGroups: [new OptionGroupObject("Group", [Option("a")])]),
        new MultiStaticSelect(options: [Option("a")], initialOptions: [Option("a")]),
        new MultiStaticSelect(optionGroups: [new OptionGroupObject("Group", [Option("a")])]),
        new MultiExternalSelect(initialOptions: [Option("a")]),
        new MultiUsersSelect(initialUsers: ["U1"]),
        new MultiChannelsSelect(initialChannels: ["C1"]),
        new MultiConversationsSelect(initialConversations: ["C1"],
            filter: new ConversationFilterObject([ConversationType.Im])),
        new FileInputElement(filetypes: ["pdf"]),
        new PlainTextInputElement(
            dispatchActionConfig: new DispatchActionConfigurationObject([TriggerActions.OnEnterPressed])),
        new WorkflowButtonElement(new PlainTextObject("Run"),
            new WorkflowObject("https://slack.com/shortcuts/Ft0/abc",
                [new CustomizableInputParameter("name", "value")]),
            "run"),
        new MessageSurface(blocks: [new SectionBlock("Text")]),
        new HomeSurface([new SectionBlock("Text")]),
        new ModalSurface("Title", [new SectionBlock("Text")])
    ];

    private static void Walk(object model, string prefix, HashSet<string> checkedProperties, List<string> mutable,
        HashSet<object> visited)
    {
        if (!visited.Add(model))
            return;

        var properties = model.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(property => property.GetIndexParameters().Length == 0);

        foreach (var property in properties)
        {
            var value = property.GetValue(model);
            if (value == null)
                continue;

            if (!IsCollection(property.PropertyType))
            {
                if (IsModel(value.GetType()))
                    Walk(value, prefix, checkedProperties, mutable, visited);
                continue;
            }

            var name = NameOf(property);
            checkedProperties.Add(name);
            CheckReadOnlyCopy(value, prefix + name, mutable);

            foreach (var item in (IEnumerable)value)
                if (item != null && IsModel(item.GetType()))
                    Walk(item, prefix, checkedProperties, mutable, visited);
        }
    }

    private static void CheckReadOnlyCopy(object collection, string name, List<string> mutable)
    {
        var type = collection.GetType();
        if (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(ReadOnlyCollection<>))
        {
            mutable.Add($"{name} ({type.Name})");
            return;
        }

        foreach (var item in (IEnumerable)collection)
            if (item != null && IsCollection(item.GetType()))
                CheckReadOnlyCopy(item, name + "[row]", mutable);
    }

    private static IEnumerable<PropertyInfo> ModelProperties()
    {
        return typeof(SlackSerializer).Assembly.GetExportedTypes()
            .Where(type => type.IsClass && !(type.IsAbstract && type.IsSealed))
            .SelectMany(type => type.GetProperties(DeclaredInstance));
    }

    private static bool IsModel(Type type)
    {
        return type.Assembly == typeof(SlackSerializer).Assembly && type.IsClass;
    }

    private static bool IsCollection(Type type)
    {
        return type != typeof(string) && typeof(IEnumerable).IsAssignableFrom(type);
    }

    private static bool IsReadOnlyListType(Type type)
    {
        if (!type.IsGenericType || type.GetGenericTypeDefinition() != typeof(IReadOnlyList<>))
            return false;

        var itemType = type.GetGenericArguments()[0];
        return !IsCollection(itemType) || IsReadOnlyListType(itemType);
    }

    private static bool IsInitOnly(MethodInfo setter)
    {
        return setter.ReturnParameter.GetRequiredCustomModifiers().Contains(typeof(IsExternalInit));
    }

    private static string NameOf(PropertyInfo property)
    {
        return $"{property.DeclaringType!.Name}.{property.Name}";
    }

    [Fact]
    public void FluentChaining_DoesNotMutateOriginalInstance()
    {
        var original = Blocks.Actions(Elements.Button("Go", "go"));
        var modified = original.Add(Elements.Button("Other", "other"));

        Assert.Single(original.Elements);
        Assert.Equal(2, modified.Elements.Count);
    }
}