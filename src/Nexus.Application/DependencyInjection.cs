using System.Globalization;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Nexus.Application.Catalog;
using Nexus.Application.Enrollments;
using Nexus.Application.Ports.In;
using Nexus.Application.Students;

namespace Nexus.Application;

public static class DependencyInjection
{
    /// <summary>Registra los casos de uso (puertos de entrada) y los validadores.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Mensajes estándar de FluentValidation en español.
        ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("es");
        // Un mensaje por campo: se detiene en la primera regla que falle.
        ValidatorOptions.Global.DefaultRuleLevelCascadeMode = CascadeMode.Stop;
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly, ServiceLifetime.Singleton, includeInternalTypes: true);

        services.AddScoped<IRegisterStudentUseCase, RegisterStudentUseCase>();
        services.AddScoped<IGetStudentUseCase, GetStudentUseCase>();
        services.AddScoped<IUpdateStudentUseCase, UpdateStudentUseCase>();
        services.AddScoped<IDeleteStudentUseCase, DeleteStudentUseCase>();
        services.AddScoped<IListStudentRegistrationsUseCase, ListStudentRegistrationsUseCase>();
        services.AddScoped<IGetClassmatesUseCase, GetClassmatesUseCase>();

        services.AddScoped<ISelectSubjectsUseCase, SelectSubjectsUseCase>();
        services.AddScoped<IEnrollInSubjectUseCase, EnrollInSubjectUseCase>();
        services.AddScoped<IDropSubjectUseCase, DropSubjectUseCase>();

        services.AddScoped<IListSubjectsUseCase, ListSubjectsUseCase>();
        services.AddScoped<IListProfessorsUseCase, ListProfessorsUseCase>();
        services.AddScoped<IListCreditProgramsUseCase, ListCreditProgramsUseCase>();

        services.TryAddSingleton(TimeProvider.System);

        return services;
    }
}