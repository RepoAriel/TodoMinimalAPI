using System;
using Microsoft.EntityFrameworkCore;
using TodoApi.Application;
using TodoApi.Domain.Interfaces;
using TodoApi.Infrastructure;

namespace TodoApi.Extensions;

public static class ServiceExtensions
{
    public static void AddApplicationServices(this IServiceCollection services, string connectionString)
    {
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new ArgumentNullException(nameof(connectionString), "La cadena de conexion no puede ser null o vacia");
        }
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlite(connectionString);
        });

        services.AddScoped<ITaskRepository, TaskRepository>();
        services.AddScoped<ITaskService, TaskService>();
    }
}
