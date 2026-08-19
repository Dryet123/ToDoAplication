using Microsoft.EntityFrameworkCore;
using ToDoApplication.DataAccess;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ToDoDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions.MigrationsAssembly(typeof(ToDoDbContext).Assembly.FullName)));

var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
