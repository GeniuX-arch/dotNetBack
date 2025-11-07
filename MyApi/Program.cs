using DotNetEnv;
using App.Configuration;
using App.Data;
using App.Persistence;
using Microsoft.EntityFrameworkCore;
using App.Modules.Login.Infraestructure.Web.Services;
using App.Modules.Login.Application;
using App.Modules.Login.Domine.Interfaces;

Env.Load(); // Carga el archivo .env

var builder = WebApplication.CreateBuilder(args);

var dbSettings = new DbSettings
{
    Host = Environment.GetEnvironmentVariable("DB_HOST") ?? "mysql-container",
    Port = Environment.GetEnvironmentVariable("DB_PORT") ?? "3306", 
    Name = Environment.GetEnvironmentVariable("DB_NAME") ?? "normal",
    User = Environment.GetEnvironmentVariable("DB_USER") ?? "geniuh",
    Password = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "geniuh1"
};

builder.Services.AddSingleton(dbSettings);
builder.Services.AddSingleton<AppDbContextFactory>();

builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    var factory = serviceProvider.GetRequiredService<AppDbContextFactory>();
    var connectionString = factory.BuildConnectionString();
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ✅ CORRECCIÓN: Registrar servicios correctamente
builder.Services.AddScoped<LoginUsuario>();
builder.Services.AddScoped<AuthService>(); // ← Agregar esta línea

builder.WebHost.UseUrls("http://0.0.0.0:8080");
// Si AuthService implementa IRepositorioUsuario, entonces:
builder.Services.AddScoped<IRepositorioUsuario, AuthService>();
// O si tienes otra clase que implementa IRepositorioUsuario:
// builder.Services.AddScoped<IRepositorioUsuario, TuClaseRepository>();

var app = builder.Build();

app.UseRouting();
app.UseAuthorization();
app.MapControllers();
app.Run();