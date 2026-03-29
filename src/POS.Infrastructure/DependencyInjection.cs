using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using POS.Application.Interfaces;
using POS.Application.Settings;
using POS.Domain.Entities;
using POS.Domain.Interfaces;
using POS.Infrastructure.Persistence;
using POS.Infrastructure.Repositories;
using POS.Infrastructure.Services;

namespace POS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // --- Strongly-typed settings ---
        services.Configure<JwtSettings>(
            configuration.GetSection(JwtSettings.SectionName));

        services.Configure<GoogleAuthSettings>(
            configuration.GetSection(GoogleAuthSettings.SectionName));

        services.Configure<FacebookAuthSettings>(
            configuration.GetSection(FacebookAuthSettings.SectionName));

        // --- EF Core + Npgsql ---
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                npgsql => npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

        // --- ASP.NET Core Identity ---
        services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        {
            options.Password.RequireDigit           = true;
            options.Password.RequiredLength         = 8;
            options.Password.RequireUppercase       = true;
            options.Password.RequireNonAlphanumeric = false;
            options.User.RequireUniqueEmail         = true;
        })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders();

        // --- Social OAuth ---
        var googleSettings   = configuration.GetSection(GoogleAuthSettings.SectionName).Get<GoogleAuthSettings>()!;
        var facebookSettings = configuration.GetSection(FacebookAuthSettings.SectionName).Get<FacebookAuthSettings>()!;

        services.AddAuthentication()
            .AddGoogle(options =>
            {
                options.ClientId     = googleSettings.ClientId;
                options.ClientSecret = googleSettings.ClientSecret;
            })
            .AddFacebook(options =>
            {
                options.AppId     = facebookSettings.AppId;
                options.AppSecret = facebookSettings.AppSecret;
            });

        // --- Repositories & Unit of Work ---
        services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // --- Services ---
        services.AddScoped<IJwtService, JwtService>();

        return services;
    }
}
