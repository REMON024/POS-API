using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using POS.API.Middleware;
using POS.Application;
using POS.Application.Settings;
using POS.Infrastructure;
using POS.Infrastructure.Persistence;
using Serilog;

// ── 1. Bootstrap Serilog from appsettings BEFORE the host builds ─────────────
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(new ConfigurationBuilder()
        .AddJsonFile("appsettings.json")
        .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", optional: true)
        .Build())
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting POS API host");

    var builder = WebApplication.CreateBuilder(args);

    // ── 2. Serilog replaces default logging ───────────────────────────────
    builder.Host.UseSerilog((ctx, services, config) =>
        config.ReadFrom.Configuration(ctx.Configuration)
              .ReadFrom.Services(services));

    // ── 3. Infrastructure (DbContext, Identity, Repositories, JWT) ────────
    builder.Services.AddInfrastructure(builder.Configuration);

    // ── 4. Application (MediatR, FluentValidation, pipeline behaviours) ───
    builder.Services.AddApplication();

    // ── 5. JWT Authentication ─────────────────────────────────────────────
    var jwtSettings = builder.Configuration
        .GetSection(JwtSettings.SectionName)
        .Get<JwtSettings>()!;

    builder.Services
        .AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey         = new SymmetricSecurityKey(
                                               Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                ValidateIssuer           = true,
                ValidIssuer              = jwtSettings.Issuer,
                ValidateAudience         = true,
                ValidAudience            = jwtSettings.Audience,
                ValidateLifetime         = true,
                ClockSkew                = TimeSpan.Zero
            };
        });

    builder.Services.AddAuthorization();

    // ── 6. Controllers ────────────────────────────────────────────────────
    builder.Services.AddControllers();

    // ── 7. Swagger / OpenAPI with JWT Bearer support ──────────────────────
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title       = "POS API",
            Version     = "v1",
            Description = "Point of Sale REST API"
        });

        var securityScheme = new OpenApiSecurityScheme
        {
            Name         = "Authorization",
            Description  = "Enter: Bearer {token}",
            In           = ParameterLocation.Header,
            Type         = SecuritySchemeType.Http,
            Scheme       = "bearer",
            BearerFormat = "JWT",
            Reference    = new OpenApiReference
            {
                Type = ReferenceType.SecurityScheme,
                Id   = JwtBearerDefaults.AuthenticationScheme
            }
        };

        c.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, securityScheme);
        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            { securityScheme, Array.Empty<string>() }
        });
    });

    // ── 8. CORS ───────────────────────────────────────────────────────────
    builder.Services.AddCors(options =>
        options.AddPolicy("AllowAll", policy =>
            policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

    // ── BUILD ─────────────────────────────────────────────────────────────
    var app = builder.Build();

    // ── 9. Middleware pipeline (ORDER IS CRITICAL) ────────────────────────
    app.UseMiddleware<GlobalExceptionMiddleware>();  // outermost — catches everything

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "POS API v1");
            c.RoutePrefix = string.Empty; // Swagger UI at root "/"
        });
    }

    app.UseHttpsRedirection();
    app.UseCors("AllowAll");
    app.UseSerilogRequestLogging();
    app.UseAuthentication();   // MUST precede UseAuthorization
    app.UseAuthorization();
    app.MapControllers();

    // ── 10. Auto-migrate + seed roles on startup ──────────────────────────
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Admin", "Manager", "Cashier" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        await POS.Infrastructure.Persistence.AccountingSeeder.SeedChartOfAccountsAsync(db);
    }

    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
