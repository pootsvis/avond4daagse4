using System.ComponentModel.DataAnnotations;
using System.Reflection;
using Xunit;

namespace Avond4Daagse.Tests.Expanded;

public class AllDtoContractTests
{
    private static readonly Assembly BackendAssembly = typeof(global::Program).Assembly;

    private static Type[] GetDtoTypes() => BackendAssembly
        .GetTypes()
        .Where(type => type.IsClass
            && !type.IsAbstract
            && type.Namespace != null
            && type.Namespace.StartsWith("Avond4DaagseBackend.DTOs", StringComparison.Ordinal))
        .OrderBy(type => type.FullName)
        .ToArray();

    [Fact]
    public void AlleDtoTypes_HebbenEenPubliekeParameterlozeConstructor()
    {
        var dtoTypes = GetDtoTypes();
        Assert.NotEmpty(dtoTypes);

        foreach (var dtoType in dtoTypes)
        {
            Assert.NotNull(dtoType.GetConstructor(Type.EmptyTypes));
            Assert.NotNull(Activator.CreateInstance(dtoType));
        }
    }

    [Fact]
    public void AlleDtoPubliekeProperties_KunnenWordenGelezenEnGeschreven()
    {
        foreach (var dtoType in GetDtoTypes())
        {
            var instance = Activator.CreateInstance(dtoType)!;
            foreach (var property in dtoType.GetProperties(BindingFlags.Instance | BindingFlags.Public))
            {
                if (property.GetIndexParameters().Length != 0)
                    continue;

                Assert.NotNull(property.GetMethod);
                if (property.SetMethod != null)
                {
                    var currentValue = property.GetValue(instance);
                    property.SetValue(instance, currentValue);
                }
                else
                {
                    // Read-only DTO properties are allowed, but must be readable.
                    _ = property.GetValue(instance);
                }
            }
        }
    }

    [Fact]
    public void AlleDtoTypes_KunnenDoorDataAnnotationsValidatorWordenGevalideerd()
    {
        foreach (var dtoType in GetDtoTypes())
        {
            var instance = Activator.CreateInstance(dtoType)!;
            var results = new List<ValidationResult>();

            // We assert that validation can run for every DTO. Whether an empty
            // instance is valid depends on the annotations on that DTO.
            _ = Validator.TryValidateObject(
                instance,
                new ValidationContext(instance),
                results,
                validateAllProperties: true);
        }
    }

    [Fact]
    public void ResponseDtos_BevattenGeenWachtwoordOfGevoeligeHashVelden()
    {
        var responseTypes = GetDtoTypes()
            .Where(type => type.Name.EndsWith("Response", StringComparison.Ordinal));

        foreach (var responseType in responseTypes)
        {
            foreach (var property in responseType.GetProperties(BindingFlags.Instance | BindingFlags.Public))
            {
                Assert.DoesNotContain("Wachtwoord", property.Name, StringComparison.OrdinalIgnoreCase);
                Assert.DoesNotContain("PasswordHash", property.Name, StringComparison.OrdinalIgnoreCase);
            }
        }
    }
}
