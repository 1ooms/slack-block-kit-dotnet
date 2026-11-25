using System.Reflection;
using System.Runtime.CompilerServices;

namespace SlackBlockKit.Tests;

/// <summary>
/// Checks that every settable model property has a <c>With{Property}</c> method, either on the model itself or as an
/// extension method for a property of an abstract base record, so any model can be built and changed fluently.
/// </summary>
public class FluentMethodTests
{
    private static readonly Assembly Library = typeof(SlackSerializer).Assembly;

    [Fact]
    public void EveryInitProperty_HasAWithMethod()
    {
        var extensionMethods = Library.GetExportedTypes()
            .Where(type => type.IsAbstract && type.IsSealed)
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static))
            .Where(method => method.IsDefined(typeof(ExtensionAttribute), false))
            .ToList();

        var missing = Library.GetExportedTypes()
            .Where(type => type.IsClass && !(type.IsAbstract && type.IsSealed))
            .SelectMany(type => type
                .GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(property => property.SetMethod?.IsPublic == true)
                .Where(property => !HasWithMethod(type, property, extensionMethods))
                .Select(property => $"{type.Name}.{property.Name}"))
            .ToList();

        Assert.True(missing.Count == 0, $"Missing With methods: {string.Join(", ", missing)}");
    }

    [Fact]
    public void WithMethods_ReturnACopy()
    {
        var button = new ButtonElement("Click", "action");

        var copy = button.WithValue("value");

        Assert.NotSame(button, copy);
        Assert.Null(button.Value);
    }

    private static bool HasWithMethod(Type type, PropertyInfo property, List<MethodInfo> extensionMethods)
    {
        var name = "With" + property.Name;
        if (type.GetMethods(BindingFlags.Public | BindingFlags.Instance).Any(method => method.Name == name))
            return true;

        // Properties of abstract records get a generic extension method constrained to the declaring type.
        return extensionMethods.Any(method => method.Name == name && method.IsGenericMethodDefinition &&
                                              method.GetGenericArguments()[0].GetGenericParameterConstraints()
                                                  .Contains(type));
    }
}