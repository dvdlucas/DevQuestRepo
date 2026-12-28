using DevQuest.Application;
using DevQuest.Repository.Interface;
using DevQuest.Service.Interfaces;
using FluentValidation;
using Xunit;

namespace DevQuest.ArchitectureTests;

public class AppBoundaryTests
{
    [Theory]
    [InlineData(typeof(JourneyApp))]
    [InlineData(typeof(PracticeApp))]
    public void AppOnlyCoordinatesServicesValidatorsAndTransactions(Type app)
    {
        var parameters = app.GetConstructors().Single().GetParameters();
        Assert.All(parameters, parameter =>
        {
            var type = parameter.ParameterType;
            var validator = type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IValidator<>);
            var service = type.IsInterface && type.Assembly == typeof(IJourneyService).Assembly;
            Assert.True(validator || service || type == typeof(IUnitOfWork),
                $"{app.Name} não deve receber {type.Name}.");
        });
    }
}
