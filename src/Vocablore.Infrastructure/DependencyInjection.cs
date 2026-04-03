using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Vocablore.Application.Interfaces;
using Vocablore.Application.Services;
using Vocablore.Domain.Interfaces;
using Vocablore.Infrastructure.Persistence;

namespace Vocablore.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // EF Core — PostgreSQL
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        // Repositories + Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Application Services
        services.AddScoped<IWordService, WordService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IGameService, GameService>();

        return services;
    }
}
