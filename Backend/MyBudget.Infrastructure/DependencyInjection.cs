using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using MyBudget.Application.Interfaces.Authentication;
using MyBudget.Application.Interfaces.Context;
using MyBudget.Application.Interfaces.Services;
using MyBudget.Infrastructure.Authentication;
using MyBudget.Infrastructure.Persistence.Context;
using MyBudget.Infrastructure.Services;

namespace MyBudget.Infrastructure;

// Şimdilik burada tanımlıyoruz, ileride kendi dosyasına taşınacak
public class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Scoped: Test Clock, TimeZone veya Kullanıcı bazlı (User Locale) saat yönetimi
        // senaryoları için her HTTP isteğinde bir kez üretilmesi (Scoped) daha doğrudur.
        services.AddScoped<IDateTimeProvider, DateTimeProvider>();
        
        // Authentication
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtProvider, JwtProvider>();

        // DbContext Kaydı
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

        // File Storage
        services.AddScoped<IFileStorageService, LocalFileStorageService>();

        // İleride Repositories vb. eklenecek (Scoped olarak).
        
        return services;
    }
}
