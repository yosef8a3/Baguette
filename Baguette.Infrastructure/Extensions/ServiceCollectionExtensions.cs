using Baguette.Application.Interfaces;
using Baguette.Infrastructure.Persistence.Repositories;
using Baguette.Infrastructure.Persistence.Contexts;
using Baguette.Infrastructure.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using Baguette.Infrastructure.Services;

namespace Baguette.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = configuration.GetSection("MongoSettings").Get<MongoSettings>()!;
        services.AddSingleton(settings);

        var client = new MongoClient(settings.ConnectionString);
        var database = client.GetDatabase(settings.DatabaseName);
        services.AddSingleton<IMongoDatabase>(database);
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<MongoDbContext>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IRecipeRepository, RecipeRepository>();
        services.AddScoped<IInventoryRepository, InventoryRepository>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<AuditService>();


        return services;
    }
}
