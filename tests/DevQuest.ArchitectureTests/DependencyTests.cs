using Xunit;
using DevQuest.Entities;
using DevQuest.Application;
using DevQuest.Services;
using DevQuest.API.Controllers.v1;

namespace DevQuest.ArchitectureTests;

public class DependencyTests
{
    [Fact]
    public void DomainUsesOnlyRuntimeLibraries() =>
        Assert.All(typeof(Journey).Assembly.GetReferencedAssemblies(),
            reference => Assert.StartsWith("System.", reference.Name));

    [Theory]
    [InlineData(typeof(JourneyApp))]
    [InlineData(typeof(JourneyService))]
    [InlineData(typeof(PracticeApp))]
    public void NoConcretePersistenceInBusinessLayers(Type type) =>
        Assert.DoesNotContain(type.Assembly.GetReferencedAssemblies(),
            a => a.Name is "DevQuest.Repository" or "DevQuest.API" || a.Name!.StartsWith("Microsoft.EntityFrameworkCore"));

    [Theory]
    [InlineData(typeof(JourneyController))]
    [InlineData(typeof(PracticeController))]
    public void ControllersOnlyInjectApplicationInterfaces(Type type) =>
        Assert.All(type.GetConstructors().Single().GetParameters(),
            p => Assert.Equal("DevQuest.Application.Interface", p.ParameterType.Namespace));
}
