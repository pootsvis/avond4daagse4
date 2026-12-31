using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Xunit;

namespace Avond4Daagse.Tests.Expanded;


public class ControllerEndpointMetadataTests
{
    private static readonly Assembly BackendAssembly = typeof(global::Program).Assembly;

    private static Type[] GetControllers() => BackendAssembly
        .GetTypes()
        .Where(type => !type.IsAbstract
            && typeof(ControllerBase).IsAssignableFrom(type)
            && type.Name.EndsWith("Controller", StringComparison.Ordinal))
        .OrderBy(type => type.Name)
        .ToArray();

    [Fact]
    public void AlleControllers_HebbenEenRoute()
    {
        var controllers = GetControllers();
        Assert.True(controllers.Length >= 20, $"Slechts {controllers.Length} controllers gevonden.");

        foreach (var controller in controllers)
        {
            var route = controller.GetCustomAttribute<RouteAttribute>(inherit: true);
            Assert.NotNull(route);
            Assert.False(string.IsNullOrWhiteSpace(route!.Template));
        }
    }

    [Fact]
    public void AllePubliekeControllerActies_HebbenEenHttpVerb()
    {
        foreach (var controller in GetControllers())
        {
            var actions = controller.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
                .Where(method => method.IsPublic
                    && !method.IsSpecialName
                    && method.GetCustomAttribute<NonActionAttribute>(inherit: true) == null)
                .ToArray();

            foreach (var action in actions)
            {
                var hasHttpVerb = action.GetCustomAttributes(inherit: true)
                    .Any(attribute => attribute is HttpMethodAttribute);
                Assert.True(hasHttpVerb, $"{controller.Name}.{action.Name} mist een HTTP-verb attribuut.");
            }
        }
    }

    [Fact]
    public void ControllersHebbenGeenDubbeleActienamen()
    {
        foreach (var controller in GetControllers())
        {
            var actionNames = controller.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
                .Where(method => method.GetCustomAttribute<NonActionAttribute>(inherit: true) == null)
                .GroupBy(method => method.Name)
                .Where(group => group.Count() > 1);

            // Overloads can be valid in MVC, so this test only ensures that any
            // overload is explicitly decorated with distinct HTTP route metadata.
            foreach (var group in actionNames)
            {
                var templates = group.Select(method => string.Join("|", method.GetCustomAttributes<HttpMethodAttribute>(true)
                    .SelectMany(attribute => attribute.HttpMethods)
                    .OrderBy(verb => verb)) + ":" + (method.GetCustomAttribute<RouteAttribute>(true)?.Template ?? ""));
                Assert.Equal(templates.Count(), templates.Distinct().Count());
            }
        }
    }
}
