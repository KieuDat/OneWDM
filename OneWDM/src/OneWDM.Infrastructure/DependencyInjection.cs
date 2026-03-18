using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OneWDM.Application.Interfaces;
using OneWDM.Domain.Interfaces;
using OneWDM.Infrastructure.Persistence;
using OneWDM.Infrastructure.Services;

namespace OneWDM.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IThemeService, ThemeService>();
        services.AddScoped<OneWDM.Application.Interfaces.IHISSyncService, OneWDM.Infrastructure.Services.HISSyncService>();

        return services;
    }
}
