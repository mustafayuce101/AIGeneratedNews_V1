using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NewsPlatform.Application.Services;
using NewsPlatform.Domain.Interfaces;
using NewsPlatform.Infrastructure.BackgroundJobs;
using NewsPlatform.Infrastructure.Data;
using NewsPlatform.Infrastructure.Identity;
using NewsPlatform.Infrastructure.Repositories;
using NewsPlatform.Infrastructure.Services;

namespace NewsPlatform.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database: use PostgreSQL in production, SQLite for local dev
        var connectionString = configuration.GetConnectionString("DefaultConnection")!;
        if (connectionString.StartsWith("Host=") || connectionString.StartsWith("Server="))
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(connectionString));
        }
        else
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(connectionString));
        }

        // Identity (core only — JWT Bearer handles authentication, no cookie schemes)
        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.Password.RequiredLength = 8;
            options.Password.RequireUppercase = true;
            options.Password.RequireDigit = true;
            options.Password.RequireNonAlphanumeric = true;
        })
        .AddRoles<IdentityRole<Guid>>()
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

        // Repositories & services
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IArticleService, ArticleService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ISeoAnalysisService, SeoAnalysisService>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<IMediaService>(sp =>
            new MediaService(sp.GetRequiredService<IUnitOfWork>(),
                Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "media")));

        // Background job queue (Channel-backed, bounded capacity = 200)
        services.AddSingleton<IBackgroundJobQueue, BackgroundJobQueue>();
        services.AddHostedService<QueuedHostedService>();
        services.AddHostedService<ScheduledPublishingService>();

        return services;
    }
}
