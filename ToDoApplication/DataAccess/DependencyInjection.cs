using Microsoft.EntityFrameworkCore;
using ToDoApplication.DataAccess.Repositories;
using ToDoApplication.Interfaces.Repositories;

namespace ToDoApplication.DataAccess;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ToDoDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                sqlOptions => sqlOptions.MigrationsAssembly(typeof(ToDoDbContext).Assembly.FullName)));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ITodoTaskRepository, TodoTaskRepository>();

        return services;
    }
}
