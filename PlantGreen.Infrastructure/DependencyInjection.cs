using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using PlantGreen.Application.Interfaces.Repositories;
using PlantGreen.Infrastructure.Implementations;

namespace PlantGreen.Infrastructure;

public static class DependencyInjection
{
    public static void AddInfrastructure(
        this IServiceCollection services)
    {
        /* services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))); */
        services.AddSingleton<IMongoDatabase>(sp =>
        {
            var config = sp.GetRequiredService<IConfiguration>();
            var connectionString = config["MongoDbSettings:ConnectionString"];
            var dbName = config["MongoDbSettings:DatabaseName"];

            var client = new MongoClient(connectionString);
            return client.GetDatabase(dbName);
        });

        /* services.AddIdentityCore<AppDbContext>(options =>
        {
            options.Password.RequiredLength = 8;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequireUppercase = true;
            options.User.RequireUniqueEmail = true;
        })
        .AddRoles<IdentityRole<int>>()
        .AddEntityFrameworkStores<AppDbContext>(); */

        services.AddScoped<IUnitOfWork, UnitOfWork>();
    }
}
