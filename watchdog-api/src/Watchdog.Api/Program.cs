using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Watchdog.Api.Hubs;
using Watchdog.Domain.Repositories;
using Watchdog.Infrastructure.Persistence;
using Watchdog.Infrastructure.Repositories;
using Watchdog.Application.Interfaces;
using Watchdog.Application.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<IAlertRepository, AlertRepository>();

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.WebHost.UseUrls("http://+:8080");
builder.Services.AddSignalR();


Env.Load();

var allowedOriginsEnv = Environment.GetEnvironmentVariable("AllowedOrigins");

if (string.IsNullOrWhiteSpace(allowedOriginsEnv))
{
    throw new Exception("❌ Variável de ambiente 'AllowedOrigins' não configurada.");
}

var allowedOrigins = allowedOriginsEnv
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
        {
            policy
                .WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
});

builder.Services.AddDbContext<WatchdogContext>((sp, options) =>
    options.UseNpgsql(Environment.GetEnvironmentVariable("ConnectionString")).UseSnakeCaseNamingConvention());

builder.Services.AddScoped<IClientService, ClientServiceFake>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WatchdogContext>();

    if (await db.Database.CanConnectAsync())
    {
        Console.WriteLine("✅ EF Core can connect to the database");
    }
    else
    {
        Console.WriteLine("❌ EF Core cannot connect to the database");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.UseCors("FrontendPolicy");

app.MapHub<HealthCheckHub>("/hubs/health");

app.Run();
