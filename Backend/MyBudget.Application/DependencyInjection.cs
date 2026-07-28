using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using System.Reflection;

namespace MyBudget.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // FluentValidation: Mevcut assembly'deki tüm Validator sınıflarını (AbstractValidator<T>) otomatik bulup kaydeder.
        services.AddValidatorsFromAssembly(assembly);
        
        // MediatR: Command/Query handler'ları otomatik bulup kaydeder.
        services.AddMediatR(cfg => 
        {
            cfg.RegisterServicesFromAssembly(assembly);
        });

        // Mapster: İleride IRegister arayüzünü uygulayan Mapster ayar dosyalarını bulup kaydedecek
        // (Şu an placeholder niteliğindedir).

        return services;
    }
}
